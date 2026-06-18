using System;
using System.ComponentModel.DataAnnotations;

namespace Delivery.Application.DTOs
{
    /// <summary>
    /// Request DTO for scheduling delivery.
    /// </summary>
    public class ScheduleDeliveryRequest
    {
        [Required(ErrorMessage = "Order ID is required.")]
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "Recipient name is required.")]
        [StringLength(150, ErrorMessage = "Recipient name cannot exceed 150 characters.")]
        public string RecipientName { get; set; } = default!;

        [Required(ErrorMessage = "Shipping address is required.")]
        [StringLength(500, ErrorMessage = "Shipping address cannot exceed 500 characters.")]
        public string ShippingAddress { get; set; } = default!;

        public ScheduleDeliveryRequest() { }

        public ScheduleDeliveryRequest(Guid orderId, string recipientName, string shippingAddress)
        {
            OrderId = orderId;
            RecipientName = recipientName;
            ShippingAddress = shippingAddress;
        }
    }
}
