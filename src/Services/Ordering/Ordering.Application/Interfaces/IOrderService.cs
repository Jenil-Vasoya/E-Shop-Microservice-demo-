using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ordering.Application.DTOs;

namespace Ordering.Application.Interfaces
{
    /// <summary>
    /// Service interface for processing and retrieving customer orders.
    /// </summary>
    public interface IOrderService
    {
        /// <summary>
        /// Creates a new order.
        /// </summary>
        Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Cancels an existing order.
        /// </summary>
        Task<OrderDto> CancelOrderAsync(CancelOrderRequest request, Guid currentUserId, string userRole, CancellationToken cancellationToken);

        /// <summary>
        /// Updates the status of an order.
        /// </summary>
        Task<OrderDto> UpdateOrderStatusAsync(UpdateOrderStatusRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves details of an order by ID.
        /// </summary>
        Task<OrderDto> GetOrderByIdAsync(Guid orderId, Guid currentUserId, string userRole, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves the order history for a user.
        /// </summary>
        Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    }
}
