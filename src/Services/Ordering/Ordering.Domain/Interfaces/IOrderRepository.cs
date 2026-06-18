using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ordering.Domain.Entities;

namespace Ordering.Domain.Interfaces
{
    /// <summary>
    /// Repository contract for Order persistence.
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Retrieves an order by its ID, including items.
        /// </summary>
        Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves all orders placed by a specific user.
        /// </summary>
        Task<IEnumerable<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

        /// <summary>
        /// Persists a new order.
        /// </summary>
        Task AddAsync(Order order, CancellationToken cancellationToken);

        /// <summary>
        /// Updates status or details of an existing order.
        /// </summary>
        Task UpdateAsync(Order order, CancellationToken cancellationToken);

        /// <summary>
        /// Executes operations within a database transaction.
        /// </summary>
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken);

        /// <summary>
        /// Checks if a delivery has started (status is InTransit=1 or Delivered=2) in the delivery schema.
        /// </summary>
        Task<bool> IsDeliveryStartedAsync(Guid orderId, CancellationToken cancellationToken);
    }
}
