using System;
using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Events;
using Payment.Application.DTOs;
using Payment.Application.Interfaces;
using NexusBridge.Shared.Exceptions;

namespace Payment.Application.Services
{
    /// <summary>
    /// Implementation of the <see cref="IPaymentService"/> interface.
    /// Coordinates repository and messaging operations for payments directly.
    /// </summary>
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IEventPublisher _eventPublisher;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentService"/> class.
        /// </summary>
        public PaymentService(IPaymentRepository paymentRepository, IEventPublisher eventPublisher)
        {
            _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
            _eventPublisher = eventPublisher ?? throw new ArgumentNullException(nameof(eventPublisher));
        }

        /// <inheritdoc />
        public async Task<PaymentDto> ProcessPaymentAsync(ProcessPaymentRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var orderDetails = await _paymentRepository.GetOrderDetailsAsync(request.OrderId, cancellationToken);
            if (orderDetails == null)
            {
                throw new AppException(ErrorType.NotFound, $"Order with ID {request.OrderId} does not exist.", "ORDER_NOT_FOUND");
            }

            if (orderDetails.Status == 4) // OrderStatus.Cancelled
            {
                throw new AppException(ErrorType.Conflict, $"Cannot process payment for Order ID {request.OrderId} because it is cancelled.", "ORDER_CANCELLED");
            }

            if (orderDetails.Status != 0) // OrderStatus.Pending is 0
            {
                throw new AppException(ErrorType.Conflict, $"Cannot process payment for Order ID {request.OrderId} because it is in state {orderDetails.Status} (only Pending orders can be paid).", "ORDER_STATUS_CONFLICT");
            }

            if (request.Amount != orderDetails.TotalAmount)
            {
                throw new AppException(ErrorType.BadRequest, $"Payment amount ({request.Amount}) must exactly match the Order total amount ({orderDetails.TotalAmount}).", "PAYMENT_AMOUNT_MISMATCH");
            }

            var existingPayment = await _paymentRepository.GetByOrderIdAsync(request.OrderId, cancellationToken);
            if (existingPayment != null && existingPayment.Status == PaymentStatus.Completed)
            {
                throw new AppException(ErrorType.Conflict, $"Payment for Order ID {request.OrderId} has already been completed.", "PAYMENT_ALREADY_COMPLETED");
            }

            if (request.Amount <= 0)
            {
                throw new AppException(ErrorType.BadRequest, "Payment amount must be greater than zero.", "INVALID_AMOUNT");
            }

            var status = PaymentStatus.Completed;
            if (request.CardNumber == "0000000000000000" || request.CardNumber.EndsWith("9999"))
            {
                status = PaymentStatus.Failed;
            }

            var transactionId = $"TXN-{Guid.NewGuid().ToString()[..8].ToUpper()}";

            var payment = new Domain.Entities.Payment
            {
                Id = Guid.NewGuid(),
                OrderId = request.OrderId,
                Amount = request.Amount,
                Status = status,
                PaymentMethod = request.PaymentMethod,
                TransactionId = transactionId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _paymentRepository.AddAsync(payment, cancellationToken);

            try
            {
                var processedEvent = new PaymentProcessedEvent(
                    payment.Id,
                    payment.OrderId,
                    payment.Amount,
                    payment.Status.ToString(),
                    payment.TransactionId,
                    payment.PaymentMethod);

                await _eventPublisher.PublishAsync(processedEvent, "payment.processed", cancellationToken);
            }
            catch
            {
                // Swallow RabbitMQ exception in local development
            }

            return new PaymentDto(
                payment.Id,
                payment.OrderId,
                payment.Amount,
                payment.Status.ToString(),
                payment.PaymentMethod,
                payment.TransactionId,
                payment.CreatedAt,
                payment.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<PaymentDto> RefundPaymentAsync(RefundPaymentRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var payment = await _paymentRepository.GetByOrderIdAsync(request.OrderId, cancellationToken);
            if (payment == null)
            {
                throw new AppException(ErrorType.NotFound, $"No payment found for order {request.OrderId}.", "PAYMENT_NOT_FOUND");
            }

            if (payment.Status != PaymentStatus.Completed)
            {
                throw new AppException(ErrorType.Conflict, $"Cannot refund payment in status '{payment.Status}'. Only Completed payments can be refunded.", "PAYMENT_REFUND_CONFLICT");
            }

            payment.Status = PaymentStatus.Refunded;
            payment.UpdatedAt = DateTime.UtcNow;

            await _paymentRepository.UpdateAsync(payment, cancellationToken);

            try
            {
                var processedEvent = new PaymentProcessedEvent(
                    payment.Id,
                    payment.OrderId,
                    payment.Amount,
                    payment.Status.ToString(),
                    payment.TransactionId,
                    payment.PaymentMethod);

                await _eventPublisher.PublishAsync(processedEvent, "payment.refunded", cancellationToken);
            }
            catch
            {
                // Swallow RabbitMQ exception in local development
            }

            return new PaymentDto(
                payment.Id,
                payment.OrderId,
                payment.Amount,
                payment.Status.ToString(),
                payment.PaymentMethod,
                payment.TransactionId,
                payment.CreatedAt,
                payment.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<PaymentDto> GetPaymentByOrderIdAsync(Guid orderId, Guid currentUserId, string userRole, CancellationToken cancellationToken)
        {
            var payment = await _paymentRepository.GetByOrderIdAsync(orderId, cancellationToken);
            if (payment == null)
            {
                throw new AppException(ErrorType.NotFound, $"No payment found for order ID {orderId}.", "PAYMENT_NOT_FOUND");
            }

            var orderDetails = await _paymentRepository.GetOrderDetailsAsync(orderId, cancellationToken);
            if (orderDetails != null && orderDetails.UserId != currentUserId && userRole != "Admin")
            {
                throw new AppException(ErrorType.Forbidden, "You do not have permission to view this payment.", "FORBIDDEN");
            }

            return new PaymentDto(
                payment.Id,
                payment.OrderId,
                payment.Amount,
                payment.Status.ToString(),
                payment.PaymentMethod,
                payment.TransactionId,
                payment.CreatedAt,
                payment.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<PaymentDto> GetPaymentByTransactionIdAsync(string transactionId, Guid currentUserId, string userRole, CancellationToken cancellationToken)
        {
            var payment = await _paymentRepository.GetByTransactionIdAsync(transactionId, cancellationToken);
            if (payment == null)
            {
                throw new AppException(ErrorType.NotFound, $"No payment found for transaction reference {transactionId}.", "PAYMENT_NOT_FOUND");
            }

            var orderDetails = await _paymentRepository.GetOrderDetailsAsync(payment.OrderId, cancellationToken);
            if (orderDetails != null && orderDetails.UserId != currentUserId && userRole != "Admin")
            {
                throw new AppException(ErrorType.Forbidden, "You do not have permission to view this payment.", "FORBIDDEN");
            }

            return new PaymentDto(
                payment.Id,
                payment.OrderId,
                payment.Amount,
                payment.Status.ToString(),
                payment.PaymentMethod,
                payment.TransactionId,
                payment.CreatedAt,
                payment.UpdatedAt);
        }
    }
}
