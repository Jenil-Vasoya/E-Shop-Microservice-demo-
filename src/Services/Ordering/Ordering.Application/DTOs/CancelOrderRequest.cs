using System;
using System.ComponentModel.DataAnnotations;

namespace Ordering.Application.DTOs
{
    /// <summary>
    /// Request DTO for cancelling an order.
    /// </summary>
    public class CancelOrderRequest
    {
        [Required(ErrorMessage = "Order ID is required.")]
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "Reason is required.")]
        public string Reason { get; set; } = default!;

        public CancelOrderRequest() { }

        public CancelOrderRequest(Guid orderId, string reason)
        {
            OrderId = orderId;
            Reason = reason;
        }
    }
}
