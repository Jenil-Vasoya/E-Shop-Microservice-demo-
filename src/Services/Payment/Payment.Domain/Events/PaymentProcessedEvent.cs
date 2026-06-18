using System;

namespace Payment.Domain.Events
{
    /// <summary>
    /// Event raised when a payment is processed.
    /// </summary>
    public class PaymentProcessedEvent
    {
        /// <summary>
        /// Gets the payment record identifier.
        /// </summary>
        public Guid PaymentId { get; }

        /// <summary>
        /// Gets the associated order identifier.
        /// </summary>
        public Guid OrderId { get; }

        /// <summary>
        /// Gets the payment amount.
        /// </summary>
        public decimal Amount { get; }

        /// <summary>
        /// Gets the payment status outcome.
        /// </summary>
        public string Status { get; }

        /// <summary>
        /// Gets the transaction identifier.
        /// </summary>
        public string TransactionId { get; }

        /// <summary>
        /// Gets the payment method used.
        /// </summary>
        public string PaymentMethod { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentProcessedEvent"/> class.
        /// </summary>
        public PaymentProcessedEvent(Guid paymentId, Guid orderId, decimal amount, string status, string transactionId, string paymentMethod)
        {
            PaymentId = paymentId;
            OrderId = orderId;
            Amount = amount;
            Status = status;
            TransactionId = transactionId;
            PaymentMethod = paymentMethod;
        }
    }
}
