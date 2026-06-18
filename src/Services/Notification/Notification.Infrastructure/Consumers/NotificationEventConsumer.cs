using System;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Notification.Domain.Entities;
using Notification.Domain.Interfaces;
using Notification.Application.Interfaces;
using Ordering.Domain.Events;
using Payment.Domain.Events;
using Delivery.Domain.Events;

namespace Notification.Infrastructure.Consumers
{
    /// <summary>
    /// Consumes events from Ordering, Payment, and Delivery services using MassTransit
    /// and triggers email dispatch simulation.
    /// </summary>
    public class NotificationEventConsumer : 
        IConsumer<OrderPlacedEvent>,
        IConsumer<OrderCancelledEvent>,
        IConsumer<PaymentProcessedEvent>,
        IConsumer<DeliveryStatusUpdatedEvent>
    {
        private readonly ILogger<NotificationEventConsumer> _logger;
        private readonly IServiceProvider _serviceProvider;

        public NotificationEventConsumer(ILogger<NotificationEventConsumer> logger, IServiceProvider serviceProvider)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public async Task Consume(ConsumeContext<OrderPlacedEvent> context)
        {
            var message = context.Message;
            var notificationMessage = $"Dear Customer, your order {message.OrderId} has been successfully placed. Total Amount: ${message.TotalAmount:F2}. We will process it shortly!";
            
            await ProcessNotificationAsync(message.UserId, message.OrderId, notificationMessage, "order.placed", context.CancellationToken);
        }

        public async Task Consume(ConsumeContext<OrderCancelledEvent> context)
        {
            var message = context.Message;
            var notificationMessage = $"Dear Customer, your order {message.OrderId} has been cancelled. Reason: {message.Reason}.";
            
            await ProcessNotificationAsync(message.UserId, message.OrderId, notificationMessage, "order.cancelled", context.CancellationToken);
        }

        public async Task Consume(ConsumeContext<PaymentProcessedEvent> context)
        {
            var message = context.Message;
            string notificationMessage = string.Empty;

            if (message.Status == "Completed")
            {
                notificationMessage = $"Dear Customer, payment of ${message.Amount:F2} for order {message.OrderId} has been completed successfully. Transaction ID: {message.TransactionId}. Status: Completed.";
                await ProcessNotificationAsync(Guid.Empty, message.OrderId, notificationMessage, "payment.processed", context.CancellationToken);
            }
            else if (message.Status == "Refunded")
            {
                notificationMessage = $"Dear Customer, your payment of ${message.Amount:F2} for order {message.OrderId} has been refunded. Transaction ID: {message.TransactionId}. Status: Refunded.";
                await ProcessNotificationAsync(Guid.Empty, message.OrderId, notificationMessage, "payment.processed", context.CancellationToken);
            }
        }

        public async Task Consume(ConsumeContext<DeliveryStatusUpdatedEvent> context)
        {
            var message = context.Message;
            if (message.Status == "InTransit")
            {
                var notificationMessage = $"Dear Customer, your order {message.OrderId} is out for delivery! Our courier is on the way.";
                await ProcessNotificationAsync(Guid.Empty, message.OrderId, notificationMessage, "delivery.status.updated", context.CancellationToken);
            }
        }

        private async Task ProcessNotificationAsync(Guid userId, Guid orderId, string notificationMessage, string eventType, System.Threading.CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(notificationMessage)) return;

            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<INotificationRepository>();

            if (userId == Guid.Empty && orderId != Guid.Empty)
            {
                var resolvedUserId = await repository.GetUserIdByOrderIdAsync(orderId, cancellationToken);
                if (resolvedUserId.HasValue)
                {
                    userId = resolvedUserId.Value;
                }
            }

            if (userId != Guid.Empty)
            {
                var registeredEmail = await repository.GetUserEmailAsync(userId, cancellationToken);
                var recipient = !string.IsNullOrEmpty(registeredEmail)
                    ? registeredEmail
                    : $"user_{userId.ToString()[..6]}@nexusbridge.com";

                var log = new NotificationLog
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Type = "Email",
                    Message = notificationMessage,
                    Recipient = recipient,
                    SentAt = DateTime.UtcNow
                };

                _logger.LogInformation("Dispatching notification to {Recipient}: {Message}", log.Recipient, log.Message);
                await repository.AddAsync(log, cancellationToken);

                try
                {
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                    var subject = GetSubjectForEventType(eventType);
                    await emailService.SendEmailAsync(recipient, subject, notificationMessage);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to dispatch email through IEmailService for user {UserId}", userId);
                }
            }
        }

        private string GetSubjectForEventType(string eventType)
        {
            return eventType switch
            {
                "order.placed" => "ShopEasy - Order Placed Successfully",
                "order.cancelled" => "ShopEasy - Order Cancelled",
                "payment.processed" => "ShopEasy - Payment Processed Successfully",
                "delivery.status.updated" => "ShopEasy - Order Out for Delivery",
                _ => "ShopEasy - Notification"
            };
        }
    }
}
