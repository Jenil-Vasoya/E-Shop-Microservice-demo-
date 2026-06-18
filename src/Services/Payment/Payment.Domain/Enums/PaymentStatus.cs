namespace Payment.Domain.Enums
{
    /// <summary>
    /// Represents the processing state of a payment.
    /// </summary>
    public enum PaymentStatus
    {
        /// <summary>
        /// Payment transaction is pending processing.
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Payment transaction completed successfully.
        /// </summary>
        Completed = 1,

        /// <summary>
        /// Payment transaction failed.
        /// </summary>
        Failed = 2,

        /// <summary>
        /// Payment has been refunded.
        /// </summary>
        Refunded = 3
    }
}
