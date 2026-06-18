using System;
using System.ComponentModel.DataAnnotations;

namespace Ordering.Application.DTOs
{
    /// <summary>
    /// Request DTO for creating a new order.
    /// </summary>
    public class CreateOrderRequest
    {
        [Required(ErrorMessage = "User ID is required.")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Shipping address is required.")]
        [StringLength(500, ErrorMessage = "Shipping address cannot exceed 500 characters.")]
        public string ShippingAddress { get; set; } = default!;

        [Required(ErrorMessage = "Billing address is required.")]
        [StringLength(500, ErrorMessage = "Billing address cannot exceed 500 characters.")]
        public string BillingAddress { get; set; } = default!;

        public CreateOrderRequest() { }

        public CreateOrderRequest(Guid userId, string shippingAddress, string billingAddress)
        {
            UserId = userId;
            ShippingAddress = shippingAddress;
            BillingAddress = billingAddress;
        }
    }
}
