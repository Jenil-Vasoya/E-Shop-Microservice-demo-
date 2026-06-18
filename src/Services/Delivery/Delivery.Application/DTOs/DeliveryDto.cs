using System;

namespace Delivery.Application.DTOs
{
    /// <summary>
    /// Represents delivery details returned by the API.
    /// </summary>
    public class DeliveryDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public string RecipientName { get; set; } = default!;
        public string ShippingAddress { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime EstimatedDeliveryTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public DeliveryDto() { }

        public DeliveryDto(Guid id, Guid orderId, string recipientName, string shippingAddress, string status, DateTime estimatedDeliveryTime, DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            OrderId = orderId;
            RecipientName = recipientName;
            ShippingAddress = shippingAddress;
            Status = status;
            EstimatedDeliveryTime = estimatedDeliveryTime;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
