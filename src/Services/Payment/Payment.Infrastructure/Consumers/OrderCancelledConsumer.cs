using System;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ShopEasy.Shared.Exceptions;
using Payment.Application.DTOs;
using Payment.Application.Interfaces;
using Ordering.Domain.Events;

namespace Payment.Infrastructure.Consumers
{
    /// <summary>
    /// Handles OrderCancelledEvent — automatically refunds payments when an order is cancelled.
    /// Replaces the raw RabbitMQ consumer loop for "order.cancelled" routing key.
    /// </summary>
    public class OrderCancelledConsumer : IConsumer<OrderCancelledEvent>
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<OrderCancelledConsumer> _logger;

        public OrderCancelledConsumer(IPaymentService paymentService, ILogger<OrderCancelledConsumer> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<OrderCancelledEvent> context)
        {
            var message = context.Message;
            _logger.LogInformation("Received OrderCancelledEvent for Order {OrderId}. Initiating automatic refund if payment exists.", message.OrderId);

            try
            {
                await _paymentService.RefundPaymentAsync(
                    new RefundPaymentRequest(message.OrderId, "Order cancelled by customer or payment failure"),
                    context.CancellationToken);

                _logger.LogInformation("Automatic refund processed successfully for Order {OrderId}.", message.OrderId);
            }
            catch (AppException ex) when (ex.ErrorType == ErrorType.NotFound)
            {
                // No payment record found — this is normal for orders cancelled before payment
                _logger.LogInformation("No payment record found for cancelled Order {OrderId}. No refund needed.", message.OrderId);
            }
            catch (AppException ex) when (ex.ErrorType == ErrorType.Conflict)
            {
                // Payment was not completed — nothing to refund
                _logger.LogInformation("Payment for Order {OrderId} was not completed ({Message}). No refund needed.", message.OrderId, ex.Message);
            }
        }
    }
}
