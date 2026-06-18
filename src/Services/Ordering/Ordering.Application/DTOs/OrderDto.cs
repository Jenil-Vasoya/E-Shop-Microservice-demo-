using System;
using System.Collections.Generic;

namespace Ordering.Application.DTOs
{
    /// <summary>
    /// Represents details of a customer order.
    /// </summary>
    public class OrderDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = default!;
        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; } = default!;
        public string BillingAddress { get; set; } = default!;
        public IEnumerable<OrderItemDto> Items { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public OrderDto() { }

        public OrderDto(Guid id, Guid userId, DateTime orderDate, string status, decimal totalAmount, string shippingAddress, string billingAddress, IEnumerable<OrderItemDto> items, DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            UserId = userId;
            OrderDate = orderDate;
            Status = status;
            TotalAmount = totalAmount;
            ShippingAddress = shippingAddress;
            BillingAddress = billingAddress;
            Items = items;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
