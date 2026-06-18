namespace Ordering.Domain.Enums
{
    /// <summary>
    /// Represents the status of an order in the system.
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// Order is placed but payment is not processed.
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Order has been paid successfully.
        /// </summary>
        Paid = 1,

        /// <summary>
        /// Order shipping is in progress or completed.
        /// </summary>
        Shipped = 2,

        /// <summary>
        /// Order has been delivered to the customer.
        /// </summary>
        Delivered = 3,

        /// <summary>
        /// Order has been cancelled.
        /// </summary>
        Cancelled = 4
    }
}
