using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Ordering.Application.DTOs;
using Ordering.Application.Interfaces;
using Ordering.Domain.Enums;
using Delivery.Domain.Events;

namespace Ordering.Infrastructure.Consumers
{
    /// <summary>
    /// Handles DeliveryStatusUpdatedEvent — updates order to Shipped or Delivered.
    /// Replaces the raw RabbitMQ consumer loop for "delivery.status.updated" routing key.
    /// </summary>
    public class DeliveryStatusUpdatedConsumer : IConsumer<DeliveryStatusUpdatedEvent>
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DeliveryStatusUpdatedConsumer> _logger;

        public DeliveryStatusUpdatedConsumer(IServiceProvider serviceProvider, ILogger<DeliveryStatusUpdatedConsumer> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<DeliveryStatusUpdatedEvent> context)
        {
            var message = context.Message;
            _logger.LogInformation("Received DeliveryStatusUpdatedEvent for Order {OrderId}. Status: {Status}", message.OrderId, message.Status);

            using var scope = _serviceProvider.CreateScope();
            var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

            if (message.Status == "InTransit")
            {
                _logger.LogInformation("Delivery InTransit. Updating Order {OrderId} to Shipped.", message.OrderId);
                await orderService.UpdateOrderStatusAsync(
                    new UpdateOrderStatusRequest(message.OrderId, OrderStatus.Shipped),
                    context.CancellationToken);
            }
            else if (message.Status == "Delivered")
            {
                _logger.LogInformation("Delivery Delivered. Updating Order {OrderId} to Delivered.", message.OrderId);
                await orderService.UpdateOrderStatusAsync(
                    new UpdateOrderStatusRequest(message.OrderId, OrderStatus.Delivered),
                    context.CancellationToken);
            }
        }
    }
}
