using System;
using System.Collections.Generic;

namespace Ordering.Application.DTOs
{
    /// <summary>
    /// Represents a shopping cart retrieved from the Cart Service.
    /// </summary>
    public class CartDto
    {
        public Guid? Id { get; set; }
        public Guid UserId { get; set; }
        public IEnumerable<CartItemDto> Items { get; set; } = default!;
        public decimal TotalAmount { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public CartDto() { }

        public CartDto(Guid? id, Guid userId, IEnumerable<CartItemDto> items, decimal totalAmount, DateTime? createdAt, DateTime? updatedAt)
        {
            Id = id;
            UserId = userId;
            Items = items;
            TotalAmount = totalAmount;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
