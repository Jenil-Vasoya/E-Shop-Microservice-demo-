using System;

namespace Ordering.Domain.Events
{
    /// <summary>
    /// Event raised when an order is cancelled.
    /// </summary>
    public class OrderCancelledEvent
    {
        /// <summary>
        /// Gets the order identifier.
        /// </summary>
        public Guid OrderId { get; }

        /// <summary>
        /// Gets the customer identifier.
        /// </summary>
        public Guid UserId { get; }

        /// <summary>
        /// Gets the reason for cancellation.
        /// </summary>
        public string Reason { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderCancelledEvent"/> class.
        /// </summary>
        public OrderCancelledEvent(Guid orderId, Guid userId, string reason)
        {
            OrderId = orderId;
            UserId = userId;
            Reason = reason;
        }
    }
}
