using System;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Ordering.Application.DTOs;
using Ordering.Application.Interfaces;
using Ordering.Domain.Enums;
using Payment.Domain.Events;

namespace Ordering.Infrastructure.Consumers
{
    /// <summary>
    /// Handles PaymentProcessedEvent — updates order to Paid or cancels it on failure.
    /// Replaces the raw RabbitMQ consumer loop for "payment.processed" routing key.
    /// </summary>
    public class PaymentProcessedConsumer : IConsumer<PaymentProcessedEvent>
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PaymentProcessedConsumer> _logger;

        public PaymentProcessedConsumer(IServiceProvider serviceProvider, ILogger<PaymentProcessedConsumer> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<PaymentProcessedEvent> context)
        {
            var message = context.Message;
            _logger.LogInformation("Received PaymentProcessedEvent for Order {OrderId}. Status: {Status}", message.OrderId, message.Status);

            // Create a DI scope — consumer is singleton but OrderService uses scoped DbContext
            using var scope = _serviceProvider.CreateScope();
            var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

            if (message.Status == "Completed")
            {
                _logger.LogInformation("Payment completed. Updating Order {OrderId} to Paid.", message.OrderId);
                await orderService.UpdateOrderStatusAsync(
                    new UpdateOrderStatusRequest(message.OrderId, OrderStatus.Paid),
                    context.CancellationToken);
            }
            else if (message.Status == "Failed")
            {
                _logger.LogWarning("Payment failed. Cancelling Order {OrderId}.", message.OrderId);
                await orderService.CancelOrderAsync(
                    new CancelOrderRequest(message.OrderId, "Payment failed during checkout"),
                    Guid.Empty,
                    "Admin",
                    context.CancellationToken);
            }
        }
    }
}
