using System;

namespace Ordering.Application.DTOs
{
    /// <summary>
    /// Represents an item within an order response.
    /// </summary>
    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public OrderItemDto() { }

        public OrderItemDto(Guid id, Guid productId, string productName, int quantity, decimal unitPrice)
        {
            Id = id;
            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}
