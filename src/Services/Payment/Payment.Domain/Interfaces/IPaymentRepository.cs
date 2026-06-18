using System;
using System.Threading;
using System.Threading.Tasks;

namespace Payment.Domain.Interfaces
{
    /// <summary>
    /// Repository contract for Payment persistence.
    /// </summary>
    public interface IPaymentRepository
    {
        /// <summary>
        /// Retrieves a payment by its unique transaction identifier.
        /// </summary>
        Task<Entities.Payment?> GetByTransactionIdAsync(string transactionId, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a payment by the associated order identifier.
        /// </summary>
        Task<Entities.Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);

        /// <summary>
        /// Persists a new payment.
        /// </summary>
        Task AddAsync(Entities.Payment payment, CancellationToken cancellationToken);

        /// <summary>
        /// Updates an existing payment.
        /// </summary>
        Task UpdateAsync(Entities.Payment payment, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves details of an order directly from the ordering schema.
        /// </summary>
        Task<OrderDbDetails?> GetOrderDetailsAsync(Guid orderId, CancellationToken cancellationToken);
    }

    /// <summary>
    /// Represents cross-schema order details retrieved by Payment Repository.
    /// </summary>
    public class OrderDbDetails
    {
        public int Status { get; set; }
        public decimal TotalAmount { get; set; }
        public Guid UserId { get; set; }
    }
}
