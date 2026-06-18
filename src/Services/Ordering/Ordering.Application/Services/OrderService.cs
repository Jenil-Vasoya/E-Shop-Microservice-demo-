using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ordering.Domain.Entities;
using Ordering.Domain.Enums;
using Ordering.Domain.Interfaces;
using Ordering.Domain.Events;
using Ordering.Application.DTOs;
using Ordering.Application.Interfaces;
using NexusBridge.Shared.Exceptions;

namespace Ordering.Application.Services
{
    /// <summary>
    /// Implementation of the <see cref="IOrderService"/> interface.
    /// Manages the transactional logic of creating, updating, and cancelling orders directly.
    /// </summary>
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartClient _cartClient;
        private readonly IProductClient _productClient;
        private readonly IEventPublisher _eventPublisher;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderService"/> class.
        /// </summary>
        public OrderService(
            IOrderRepository orderRepository,
            ICartClient cartClient,
            IProductClient productClient,
            IEventPublisher eventPublisher)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _cartClient = cartClient ?? throw new ArgumentNullException(nameof(cartClient));
            _productClient = productClient ?? throw new ArgumentNullException(nameof(productClient));
            _eventPublisher = eventPublisher ?? throw new ArgumentNullException(nameof(eventPublisher));
        }

        /// <inheritdoc />
        public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            OrderDto? orderResult = null;

            await _orderRepository.ExecuteInTransactionAsync(async () =>
            {
                var cart = await _cartClient.GetCartByUserIdAsync(request.UserId, cancellationToken);
                if (cart == null || !cart.Items.Any())
                {
                    throw new AppException(ErrorType.BadRequest, "Cannot place an order because the shopping cart is empty.", "CART_EMPTY");
                }

                foreach (var item in cart.Items)
                {
                    var (currentPrice, isActive) = await _productClient.GetProductPriceAndStatusAsync(item.ProductId, cancellationToken);
                    if (!isActive)
                    {
                        throw new AppException(ErrorType.BadRequest, $"Product '{item.ProductName}' is inactive and cannot be ordered.", "PRODUCT_INACTIVE");
                    }

                    if (item.UnitPrice != currentPrice)
                    {
                        throw new AppException(ErrorType.BadRequest, $"Price mismatch for product '{item.ProductName}'. Cart price: {item.UnitPrice}, Actual price: {currentPrice}. Please update your cart.", "PRICE_MISMATCH");
                    }

                    await _productClient.ReserveStockAsync(item.ProductId, item.Quantity, cancellationToken);
                }

                await _cartClient.ClearCartByUserIdAsync(request.UserId, cancellationToken);

                var orderId = Guid.NewGuid();
                var orderItems = cart.Items.Select(item => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList();

                var totalAmount = orderItems.Sum(i => i.UnitPrice * i.Quantity);

                var order = new Order
                {
                    Id = orderId,
                    UserId = request.UserId,
                    OrderDate = DateTime.UtcNow,
                    Status = OrderStatus.Pending,
                    TotalAmount = totalAmount,
                    ShippingAddress = request.ShippingAddress,
                    BillingAddress = request.BillingAddress,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Items = orderItems
                };

                await _orderRepository.AddAsync(order, cancellationToken);

                try
                {
                    var eventItems = order.Items.Select(i => new OrderPlacedItem(i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)).ToList();
                    var placedEvent = new OrderPlacedEvent(order.Id, order.UserId, order.TotalAmount, order.ShippingAddress, eventItems);
                    await _eventPublisher.PublishAsync(placedEvent, "order.placed", cancellationToken);
                }
                catch
                {
                    // Ignore messaging broker failure
                }

                orderResult = new OrderDto(
                    order.Id,
                    order.UserId,
                    order.OrderDate,
                    order.Status.ToString(),
                    order.TotalAmount,
                    order.ShippingAddress,
                    order.BillingAddress,
                    order.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)),
                    order.CreatedAt,
                    order.UpdatedAt);

            }, cancellationToken);

            if (orderResult == null)
            {
                throw new AppException(ErrorType.BadRequest, "Failed to create the order transaction.", "ORDER_CREATION_FAILED");
            }

            return orderResult;
        }

        /// <inheritdoc />
        public async Task<OrderDto> CancelOrderAsync(CancelOrderRequest request, Guid currentUserId, string userRole, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            OrderDto? orderResult = null;

            await _orderRepository.ExecuteInTransactionAsync(async () =>
            {
                var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
                if (order == null)
                {
                    throw new AppException(ErrorType.NotFound, $"Order with ID {request.OrderId} does not exist.", "ORDER_NOT_FOUND");
                }

                if (order.UserId != currentUserId && userRole != "Admin")
                {
                    throw new AppException(ErrorType.Forbidden, "You do not have permission to cancel this order.", "FORBIDDEN");
                }

                if (order.Status == OrderStatus.Cancelled)
                {
                    throw new AppException(ErrorType.Conflict, "Order is already cancelled.", "ORDER_ALREADY_CANCELLED");
                }

                if (order.Status == OrderStatus.Shipped || order.Status == OrderStatus.Delivered)
                {
                    throw new AppException(ErrorType.Conflict, $"Cannot cancel order in status '{order.Status}'.", "ORDER_STATUS_CONFLICT");
                }

                var isDeliveryStarted = await _orderRepository.IsDeliveryStartedAsync(request.OrderId, cancellationToken);
                if (isDeliveryStarted)
                {
                    throw new AppException(ErrorType.Conflict, "Cannot cancel order because the delivery process has already started.", "DELIVERY_STARTED");
                }

                foreach (var item in order.Items)
                {
                    var currentStock = await _productClient.GetProductStockAsync(item.ProductId, cancellationToken);
                    var restoredStock = currentStock + item.Quantity;
                    await _productClient.UpdateStockAsync(item.ProductId, restoredStock, cancellationToken);
                }

                order.Status = OrderStatus.Cancelled;
                order.UpdatedAt = DateTime.UtcNow;

                await _orderRepository.UpdateAsync(order, cancellationToken);

                try
                {
                    var cancelEvent = new OrderCancelledEvent(order.Id, order.UserId, request.Reason);
                    await _eventPublisher.PublishAsync(cancelEvent, "order.cancelled", cancellationToken);
                }
                catch
                {
                    // Ignore messaging broker failure
                }

                orderResult = new OrderDto(
                    order.Id,
                    order.UserId,
                    order.OrderDate,
                    order.Status.ToString(),
                    order.TotalAmount,
                    order.ShippingAddress,
                    order.BillingAddress,
                    order.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)),
                    order.CreatedAt,
                    order.UpdatedAt);

            }, cancellationToken);

            if (orderResult == null)
            {
                throw new AppException(ErrorType.BadRequest, "Failed to cancel the order transaction.", "ORDER_CANCELLATION_FAILED");
            }

            return orderResult;
        }

        /// <inheritdoc />
        public async Task<OrderDto> UpdateOrderStatusAsync(UpdateOrderStatusRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
            if (order == null)
            {
                throw new AppException(ErrorType.NotFound, $"Order with ID {request.OrderId} does not exist.", "ORDER_NOT_FOUND");
            }

            var previousStatus = order.Status;
            order.Status = request.Status;
            order.UpdatedAt = DateTime.UtcNow;

            await _orderRepository.UpdateAsync(order, cancellationToken);

            // Publish OrderPaidEvent if the status transitions to Paid
            if (request.Status == OrderStatus.Paid && previousStatus != OrderStatus.Paid)
            {
                try
                {
                    var paidEvent = new OrderPaidEvent(order.Id, order.UserId, order.ShippingAddress, order.TotalAmount);
                    await _eventPublisher.PublishAsync(paidEvent, "order.paid", cancellationToken);
                }
                catch
                {
                    // Ignore messaging broker failure
                }
            }

            return new OrderDto(
                order.Id,
                order.UserId,
                order.OrderDate,
                order.Status.ToString(),
                order.TotalAmount,
                order.ShippingAddress,
                order.BillingAddress,
                order.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)),
                order.CreatedAt,
                order.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<OrderDto> GetOrderByIdAsync(Guid orderId, Guid currentUserId, string userRole, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
            if (order == null)
            {
                throw new AppException(ErrorType.NotFound, $"Order with ID {orderId} does not exist.", "ORDER_NOT_FOUND");
            }

            if (order.UserId != currentUserId && userRole != "Admin")
            {
                throw new AppException(ErrorType.Forbidden, "You do not have permission to view this order.", "FORBIDDEN");
            }

            return new OrderDto(
                order.Id,
                order.UserId,
                order.OrderDate,
                order.Status.ToString(),
                order.TotalAmount,
                order.ShippingAddress,
                order.BillingAddress,
                order.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)),
                order.CreatedAt,
                order.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            var orders = await _orderRepository.GetByUserIdAsync(userId, cancellationToken);
            return orders.Select(order => new OrderDto(
                order.Id,
                order.UserId,
                order.OrderDate,
                order.Status.ToString(),
                order.TotalAmount,
                order.ShippingAddress,
                order.BillingAddress,
                order.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)),
                order.CreatedAt,
                order.UpdatedAt)).ToList();
        }
    }
}
