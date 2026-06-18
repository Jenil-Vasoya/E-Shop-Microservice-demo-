using System;

namespace Cart.Application.DTOs
{
    /// <summary>
    /// Data Transfer Object representing an item in the cart.
    /// </summary>
    public class CartItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime AddedAt { get; set; }

        public CartItemDto() { }

        public CartItemDto(Guid id, Guid productId, string productName, decimal unitPrice, int quantity, string? imageUrl, DateTime addedAt)
        {
            Id = id;
            ProductId = productId;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
            ImageUrl = imageUrl;
            AddedAt = addedAt;
        }
    }
}
