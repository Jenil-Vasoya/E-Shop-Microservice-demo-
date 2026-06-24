using System;

namespace Delivery.Domain.Events
{
    /// <summary>
    /// Event raised when the status of a delivery changes.
    /// </summary>
    public class DeliveryStatusUpdatedEvent
    {
        /// <summary>
        /// Gets the delivery identifier.
        /// </summary>
        public Guid DeliveryId { get; }

        /// <summary>
        /// Gets the associated order identifier.
        /// </summary>
        public Guid OrderId { get; }

        /// <summary>
        /// Gets the updated status of the delivery.
        /// </summary>
        public string Status { get; }

        /// <summary>
        /// Gets the estimated delivery time.
        /// </summary>
        public DateTime EstimatedDeliveryTime { get; }

        /// <summary>
        /// Gets the shipping address for the delivery.
        /// </summary>
        public string ShippingAddress { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeliveryStatusUpdatedEvent"/> class.
        /// </summary>
        public DeliveryStatusUpdatedEvent(Guid deliveryId, Guid orderId, string status, DateTime estimatedDeliveryTime, string shippingAddress)
        {
            DeliveryId = deliveryId;
            OrderId = orderId;
            Status = status;
            EstimatedDeliveryTime = estimatedDeliveryTime;
            ShippingAddress = shippingAddress;
        }
    }
}
