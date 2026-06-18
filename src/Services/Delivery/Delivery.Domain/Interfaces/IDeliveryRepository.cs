using System;
using System.Threading;
using System.Threading.Tasks;

namespace Delivery.Domain.Interfaces
{
    /// <summary>
    /// Repository contract for Delivery scheduling and tracking.
    /// </summary>
    public interface IDeliveryRepository
    {
        /// <summary>
        /// Retrieves a delivery by its identifier.
        /// </summary>
        Task<Entities.Delivery?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a delivery schedule associated with an order ID.
        /// </summary>
        Task<Entities.Delivery?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);

        /// <summary>
        /// Persists a new delivery schedule.
        /// </summary>
        Task AddAsync(Entities.Delivery delivery, CancellationToken cancellationToken);

        /// <summary>
        /// Updates status or details of an existing delivery.
        /// </summary>
        Task UpdateAsync(Entities.Delivery delivery, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves the user ID of the user who placed the order directly from the ordering schema.
        /// </summary>
        Task<Guid?> GetOrderUserIdAsync(Guid orderId, CancellationToken cancellationToken);
    }
}
