using System;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities
{
    /// <summary>
    /// Represents a payment transaction in the system.
    /// </summary>
    public class Payment
    {
        /// <summary>
        /// Gets or sets the unique identifier of the payment.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the associated order identifier.
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Gets or sets the payment amount.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the payment status.
        /// </summary>
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        /// <summary>
        /// Gets or sets the method used for the payment (e.g. Card, PayPal).
        /// </summary>
        public string PaymentMethod { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the transaction reference returned by the gateway.
        /// </summary>
        public string TransactionId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets when the payment record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets when the payment record was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
