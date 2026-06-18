using System;
using System.Threading;
using System.Threading.Tasks;
using Delivery.Application.DTOs;

namespace Delivery.Application.Interfaces
{
    /// <summary>
    /// Service interface for scheduling and tracking packages.
    /// </summary>
    public interface IDeliveryService
    {
        /// <summary>
        /// Schedules a new shipment delivery.
        /// </summary>
        Task<DeliveryDto> ScheduleDeliveryAsync(ScheduleDeliveryRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Updates the status of an ongoing delivery.
        /// </summary>
        Task<DeliveryDto> UpdateDeliveryStatusAsync(UpdateDeliveryStatusRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves delivery tracking details by order ID.
        /// </summary>
        Task<DeliveryDto> GetDeliveryByOrderIdAsync(Guid orderId, Guid currentUserId, string userRole, CancellationToken cancellationToken);

        /// <summary>
        /// Cancels a delivery by order ID.
        /// </summary>
        Task CancelDeliveryAsync(Guid orderId, CancellationToken cancellationToken);
    }
}
