using System;

namespace Ordering.Domain.Events
{
    /// <summary>
    /// Event raised when an order has been paid.
    /// </summary>
    public class OrderPaidEvent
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
        /// Gets the shipping destination address.
        /// </summary>
        public string ShippingAddress { get; }

        /// <summary>
        /// Gets the total amount paid.
        /// </summary>
        public decimal Amount { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderPaidEvent"/> class.
        /// </summary>
        public OrderPaidEvent(Guid orderId, Guid userId, string shippingAddress, decimal amount)
        {
            OrderId = orderId;
            UserId = userId;
            ShippingAddress = shippingAddress;
            Amount = amount;
        }
    }
}
