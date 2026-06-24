using System;
using System.Threading;
using System.Threading.Tasks;
using Delivery.Domain.Entities;
using Delivery.Domain.Enums;
using Delivery.Domain.Interfaces;
using Delivery.Domain.Events;
using Delivery.Application.DTOs;
using Delivery.Application.Interfaces;
using ShopEasy.Shared.Exceptions;

namespace Delivery.Application.Services
{
    /// <summary>
    /// Implementation of the <see cref="IDeliveryService"/> interface.
    /// Manages package scheduling and tracking directly.
    /// </summary>
    public class DeliveryService : IDeliveryService
    {
        private readonly IDeliveryRepository _deliveryRepository;
        private readonly IEventPublisher _eventPublisher;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeliveryService"/> class.
        /// </summary>
        public DeliveryService(IDeliveryRepository deliveryRepository, IEventPublisher eventPublisher)
        {
            _deliveryRepository = deliveryRepository ?? throw new ArgumentNullException(nameof(deliveryRepository));
            _eventPublisher = eventPublisher ?? throw new ArgumentNullException(nameof(eventPublisher));
        }

        /// <inheritdoc />
        public async Task<DeliveryDto> ScheduleDeliveryAsync(ScheduleDeliveryRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var existingDelivery = await _deliveryRepository.GetByOrderIdAsync(request.OrderId, cancellationToken);
            if (existingDelivery != null)
            {
                return new DeliveryDto(
                    existingDelivery.Id,
                    existingDelivery.OrderId,
                    existingDelivery.RecipientName,
                    existingDelivery.ShippingAddress,
                    existingDelivery.Status.ToString(),
                    existingDelivery.EstimatedDeliveryTime,
                    existingDelivery.CreatedAt,
                    existingDelivery.UpdatedAt);
            }

            var delivery = new Domain.Entities.Delivery
            {
                Id = Guid.NewGuid(),
                OrderId = request.OrderId,
                RecipientName = request.RecipientName,
                ShippingAddress = request.ShippingAddress,
                Status = DeliveryStatus.Scheduled,
                EstimatedDeliveryTime = DateTime.UtcNow.AddDays(3),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _deliveryRepository.AddAsync(delivery, cancellationToken);

            try
            {
                var statusEvent = new DeliveryStatusUpdatedEvent(
                    delivery.Id,
                    delivery.OrderId,
                    delivery.Status.ToString(),
                    delivery.EstimatedDeliveryTime,
                    delivery.ShippingAddress);

                await _eventPublisher.PublishAsync(statusEvent, "delivery.status.updated", cancellationToken);
            }
            catch
            {
                // Swallow connection issues in dev
            }

            return new DeliveryDto(
                delivery.Id,
                delivery.OrderId,
                delivery.RecipientName,
                delivery.ShippingAddress,
                delivery.Status.ToString(),
                delivery.EstimatedDeliveryTime,
                delivery.CreatedAt,
                delivery.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<DeliveryDto> UpdateDeliveryStatusAsync(UpdateDeliveryStatusRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var delivery = await _deliveryRepository.GetByIdAsync(request.DeliveryId, cancellationToken);
            if (delivery == null)
            {
                throw new AppException(ErrorType.NotFound, $"Delivery schedule with ID {request.DeliveryId} not found.", "DELIVERY_NOT_FOUND");
            }

            if (delivery.Status == DeliveryStatus.Cancelled)
            {
                throw new AppException(ErrorType.Conflict, "Cannot update status of a cancelled delivery.", "DELIVERY_CANCELLED");
            }

            delivery.Status = request.Status;
            delivery.UpdatedAt = DateTime.UtcNow;

            await _deliveryRepository.UpdateAsync(delivery, cancellationToken);

            try
            {
                var statusEvent = new DeliveryStatusUpdatedEvent(
                    delivery.Id,
                    delivery.OrderId,
                    delivery.Status.ToString(),
                    delivery.EstimatedDeliveryTime,
                    delivery.ShippingAddress);

                await _eventPublisher.PublishAsync(statusEvent, "delivery.status.updated", cancellationToken);
            }
            catch
            {
                // Swallow connection issues in dev
            }

            return new DeliveryDto(
                delivery.Id,
                delivery.OrderId,
                delivery.RecipientName,
                delivery.ShippingAddress,
                delivery.Status.ToString(),
                delivery.EstimatedDeliveryTime,
                delivery.CreatedAt,
                delivery.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<DeliveryDto> GetDeliveryByOrderIdAsync(Guid orderId, Guid currentUserId, string userRole, CancellationToken cancellationToken)
        {
            var delivery = await _deliveryRepository.GetByOrderIdAsync(orderId, cancellationToken);
            if (delivery == null)
            {
                throw new AppException(ErrorType.NotFound, $"No delivery schedule found for order ID {orderId}.", "DELIVERY_NOT_FOUND");
            }

            var orderUserId = await _deliveryRepository.GetOrderUserIdAsync(orderId, cancellationToken);
            if (orderUserId != null && orderUserId != currentUserId && userRole != "Admin")
            {
                throw new AppException(ErrorType.Forbidden, "You do not have permission to view this delivery schedule.", "FORBIDDEN");
            }

            return new DeliveryDto(
                delivery.Id,
                delivery.OrderId,
                delivery.RecipientName,
                delivery.ShippingAddress,
                delivery.Status.ToString(),
                delivery.EstimatedDeliveryTime,
                delivery.CreatedAt,
                delivery.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task CancelDeliveryAsync(Guid orderId, CancellationToken cancellationToken)
        {
            var delivery = await _deliveryRepository.GetByOrderIdAsync(orderId, cancellationToken);
            if (delivery != null)
            {
                if (delivery.Status == DeliveryStatus.InTransit || delivery.Status == DeliveryStatus.Delivered)
                {
                    return;
                }

                delivery.Status = DeliveryStatus.Cancelled;
                delivery.UpdatedAt = DateTime.UtcNow;
                await _deliveryRepository.UpdateAsync(delivery, cancellationToken);

                try
                {
                    var statusEvent = new DeliveryStatusUpdatedEvent(
                        delivery.Id,
                        delivery.OrderId,
                        delivery.Status.ToString(),
                        delivery.EstimatedDeliveryTime,
                        delivery.ShippingAddress);

                    await _eventPublisher.PublishAsync(statusEvent, "delivery.status.updated", cancellationToken);
                }
                catch
                {
                    // Swallow connection issues in dev
                }
            }
            else
            {
                var newDelivery = new Domain.Entities.Delivery
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    RecipientName = "Customer",
                    ShippingAddress = "Cancelled Order",
                    Status = DeliveryStatus.Cancelled,
                    EstimatedDeliveryTime = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _deliveryRepository.AddAsync(newDelivery, cancellationToken);

                try
                {
                    var statusEvent = new DeliveryStatusUpdatedEvent(
                        newDelivery.Id,
                        newDelivery.OrderId,
                        newDelivery.Status.ToString(),
                        newDelivery.EstimatedDeliveryTime,
                        newDelivery.ShippingAddress);

                    await _eventPublisher.PublishAsync(statusEvent, "delivery.status.updated", cancellationToken);
                }
                catch
                {
                    // Swallow connection issues in dev
                }
            }
        }
    }
}
