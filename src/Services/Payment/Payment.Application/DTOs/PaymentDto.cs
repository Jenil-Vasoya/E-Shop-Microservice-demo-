using System;

namespace Payment.Application.DTOs
{
    /// <summary>
    /// Represents payment details returned by the API.
    /// </summary>
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = default!;
        public string PaymentMethod { get; set; } = default!;
        public string TransactionId { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public PaymentDto() { }

        public PaymentDto(Guid id, Guid orderId, decimal amount, string status, string paymentMethod, string transactionId, DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            OrderId = orderId;
            Amount = amount;
            Status = status;
            PaymentMethod = paymentMethod;
            TransactionId = transactionId;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
