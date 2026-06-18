using System;
using Delivery.Domain.Enums;

namespace Delivery.Domain.Entities
{
    /// <summary>
    /// Represents a delivery schedule.
    /// </summary>
    public class Delivery
    {
        /// <summary>
        /// Gets or sets the unique identifier of the delivery.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the associated order identifier.
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Gets or sets the recipient's name.
        /// </summary>
        public string RecipientName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the shipping address destination.
        /// </summary>
        public string ShippingAddress { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the current delivery status.
        /// </summary>
        public DeliveryStatus Status { get; set; } = DeliveryStatus.Scheduled;

        /// <summary>
        /// Gets or sets the estimated delivery time.
        /// </summary>
        public DateTime EstimatedDeliveryTime { get; set; } = DateTime.UtcNow.AddDays(3);

        /// <summary>
        /// Gets or sets when the delivery record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets when the delivery record was last modified.
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
