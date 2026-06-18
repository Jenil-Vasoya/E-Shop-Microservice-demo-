using System;
using System.ComponentModel.DataAnnotations;

namespace Payment.Application.DTOs
{
    /// <summary>
    /// Request DTO for refunding payments.
    /// </summary>
    public class RefundPaymentRequest
    {
        [Required(ErrorMessage = "Order ID is required.")]
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "Refund reason is required.")]
        public string Reason { get; set; } = default!;

        public RefundPaymentRequest() { }

        public RefundPaymentRequest(Guid orderId, string reason)
        {
            OrderId = orderId;
            Reason = reason;
        }
    }
}
