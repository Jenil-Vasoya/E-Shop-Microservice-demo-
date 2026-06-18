using System;
using System.ComponentModel.DataAnnotations;

namespace Payment.Application.DTOs
{
    /// <summary>
    /// Request DTO for processing payments.
    /// </summary>
    public class ProcessPaymentRequest
    {
        [Required(ErrorMessage = "Order ID is required.")]
        public Guid OrderId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment method is required.")]
        [StringLength(50, ErrorMessage = "Payment method cannot exceed 50 characters.")]
        public string PaymentMethod { get; set; } = default!;

        [Required(ErrorMessage = "Card number is required.")]
        [CreditCard(ErrorMessage = "Invalid credit card number.")]
        public string CardNumber { get; set; } = default!;

        [Required(ErrorMessage = "Expiry date is required.")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/[0-9]{2}$", ErrorMessage = "Expiry date must be in MM/YY format.")]
        public string ExpiryDate { get; set; } = default!;

        [Required(ErrorMessage = "CVV is required.")]
        [RegularExpression(@"^[0-9]{3,4}$", ErrorMessage = "CVV must be 3 or 4 digits.")]
        public string Cvv { get; set; } = default!;
    }
}
