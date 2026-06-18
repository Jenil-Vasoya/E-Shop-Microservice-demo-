using System;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Delivery.Application.Interfaces;
using Ordering.Domain.Events;

namespace Delivery.Infrastructure.Consumers
{
    /// <summary>
    /// Handles OrderCancelledEvent in Delivery service — cancels any scheduled delivery for the order.
    /// Replaces the raw RabbitMQ consumer loop for "order.cancelled" routing key in Delivery.
    /// </summary>
    public class OrderCancelledConsumer : IConsumer<OrderCancelledEvent>
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OrderCancelledConsumer> _logger;

        public OrderCancelledConsumer(IServiceProvider serviceProvider, ILogger<OrderCancelledConsumer> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<OrderCancelledEvent> context)
        {
            var message = context.Message;
            _logger.LogInformation("Received OrderCancelledEvent for Order {OrderId}. Cancelling delivery.", message.OrderId);

            using var scope = _serviceProvider.CreateScope();
            var deliveryService = scope.ServiceProvider.GetRequiredService<IDeliveryService>();

            await deliveryService.CancelDeliveryAsync(message.OrderId, context.CancellationToken);

            _logger.LogInformation("Delivery cancellation processed for Order {OrderId}.", message.OrderId);
        }
    }
}
