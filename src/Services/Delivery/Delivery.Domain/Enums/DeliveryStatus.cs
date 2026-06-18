namespace Delivery.Domain.Enums
{
    /// <summary>
    /// Represents the status of a scheduled order delivery.
    /// </summary>
    public enum DeliveryStatus
    {
        /// <summary>
        /// Delivery is scheduled but not shipped.
        /// </summary>
        Scheduled = 0,

        /// <summary>
        /// Delivery package is in transit with courier.
        /// </summary>
        InTransit = 1,

        /// <summary>
        /// Package has been successfully delivered.
        /// </summary>
        Delivered = 2,

        /// <summary>
        /// Delivery failed (e.g. address incorrect, customer absent).
        /// </summary>
        Failed = 3,

        /// <summary>
        /// Delivery has been cancelled.
        /// </summary>
        Cancelled = 4
    }
}
