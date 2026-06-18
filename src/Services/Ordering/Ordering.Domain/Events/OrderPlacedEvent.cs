using System;
using System.Collections.Generic;

namespace Ordering.Domain.Events
{
    /// <summary>
    /// Event raised when a new order is placed.
    /// </summary>
    public class OrderPlacedEvent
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
        /// Gets the order total cost.
        /// </summary>
        public decimal TotalAmount { get; }

        /// <summary>
        /// Gets the shipping address.
        /// </summary>
        public string ShippingAddress { get; }

        /// <summary>
        /// Gets the list of items placed.
        /// </summary>
        public List<OrderPlacedItem> Items { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderPlacedEvent"/> class.
        /// </summary>
        public OrderPlacedEvent(Guid orderId, Guid userId, decimal totalAmount, string shippingAddress, List<OrderPlacedItem> items)
        {
            OrderId = orderId;
            UserId = userId;
            TotalAmount = totalAmount;
            ShippingAddress = shippingAddress;
            Items = items;
        }
    }

    /// <summary>
    /// Represents an item in the OrderPlacedEvent.
    /// </summary>
    public class OrderPlacedItem
    {
        /// <summary>
        /// Gets the product identifier.
        /// </summary>
        public Guid ProductId { get; }

        /// <summary>
        /// Gets the name of the product.
        /// </summary>
        public string ProductName { get; }

        /// <summary>
        /// Gets the quantity purchased.
        /// </summary>
        public int Quantity { get; }

        /// <summary>
        /// Gets the price per unit.
        /// </summary>
        public decimal UnitPrice { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderPlacedItem"/> class.
        /// </summary>
        public OrderPlacedItem(Guid productId, string productName, int quantity, decimal unitPrice)
        {
            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}
