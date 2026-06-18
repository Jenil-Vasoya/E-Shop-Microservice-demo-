using System;
using System.Collections.Generic;
using Ordering.Domain.Enums;

namespace Ordering.Domain.Entities
{
    /// <summary>
    /// Represents a customer order in the system.
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Gets or sets the unique identifier of the order.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the customer user identifier.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Gets or sets the order placement date.
        /// </summary>
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the current status of the order.
        /// </summary>
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        /// <summary>
        /// Gets or sets the total cost of the order.
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Gets or sets the shipping destination address.
        /// </summary>
        public string ShippingAddress { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the billing address.
        /// </summary>
        public string BillingAddress { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the timestamp when the order record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the timestamp when the order record was last modified.
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the list of items associated with this order.
        /// </summary>
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Gets or sets the row version for optimistic concurrency.
        /// </summary>
        public uint RowVersion { get; set; }
    }
}
