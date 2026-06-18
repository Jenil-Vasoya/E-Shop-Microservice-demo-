using System;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Delivery.Application.DTOs;
using Delivery.Application.Interfaces;
using Ordering.Domain.Events;

namespace Delivery.Infrastructure.Consumers
{
    /// <summary>
    /// Handles OrderPaidEvent — automatically schedules delivery when payment is confirmed.
    /// Replaces the raw RabbitMQ consumer loop for "order.paid" routing key.
    /// </summary>
    public class OrderPaidConsumer : IConsumer<OrderPaidEvent>
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OrderPaidConsumer> _logger;

        public OrderPaidConsumer(IServiceProvider serviceProvider, ILogger<OrderPaidConsumer> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<OrderPaidEvent> context)
        {
            var message = context.Message;
            _logger.LogInformation("Received OrderPaidEvent for Order {OrderId}. Scheduling delivery to {ShippingAddress}.",
                message.OrderId, message.ShippingAddress);

            var recipientName = $"Customer (User {message.UserId.ToString()[..6]})";

            using var scope = _serviceProvider.CreateScope();
            var deliveryService = scope.ServiceProvider.GetRequiredService<IDeliveryService>();

            var request = new ScheduleDeliveryRequest(message.OrderId, recipientName, message.ShippingAddress);
            await deliveryService.ScheduleDeliveryAsync(request, context.CancellationToken);

            _logger.LogInformation("Delivery scheduled successfully for Order {OrderId}.", message.OrderId);
        }
    }
}
