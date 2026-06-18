using System;
using System.Threading;
using System.Threading.Tasks;
using Payment.Application.DTOs;

namespace Payment.Application.Interfaces
{
    /// <summary>
    /// Service interface for processing and managing payment transactions.
    /// </summary>
    public interface IPaymentService
    {
        /// <summary>
        /// Processes a payment transaction.
        /// </summary>
        Task<PaymentDto> ProcessPaymentAsync(ProcessPaymentRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Refunds an existing completed payment transaction.
        /// </summary>
        Task<PaymentDto> RefundPaymentAsync(RefundPaymentRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves payment details by order ID.
        /// </summary>
        Task<PaymentDto> GetPaymentByOrderIdAsync(Guid orderId, Guid currentUserId, string userRole, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves payment details by transaction ID.
        /// </summary>
        Task<PaymentDto> GetPaymentByTransactionIdAsync(string transactionId, Guid currentUserId, string userRole, CancellationToken cancellationToken);
    }
}
