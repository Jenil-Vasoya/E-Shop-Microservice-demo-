using System;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Notification.Domain.Entities;
using Notification.Domain.Interfaces;
using Notification.Application.Interfaces;
using Notification.Infrastructure.Consumers;
using Ordering.Domain.Events;
using Xunit;

namespace Notification.UnitTests.Consumers
{
    public class NotificationEventConsumerTests
    {
        private readonly Mock<INotificationRepository> _mockRepository;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly Mock<ILogger<NotificationEventConsumer>> _mockConsumerLogger;

        public NotificationEventConsumerTests()
        {
            _mockRepository = new Mock<INotificationRepository>();
            _mockEmailService = new Mock<IEmailService>();
            _mockConsumerLogger = new Mock<ILogger<NotificationEventConsumer>>();
        }

        [Fact]
        public async Task NotificationEventConsumer_ShouldLogAndSendEmail_WhenOrderPlacedEventConsumed()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mockRepository.Object);
            services.AddSingleton(_mockEmailService.Object);
            services.AddSingleton(_mockConsumerLogger.Object);
            services.AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<NotificationEventConsumer>();
            });

            var provider = services.BuildServiceProvider();
            var harness = provider.GetRequiredService<ITestHarness>();
            await harness.Start();

            var orderId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var orderPlaced = new OrderPlacedEvent(
                orderId,
                userId,
                99.99m,
                "123 Street Address",
                new System.Collections.Generic.List<Ordering.Domain.Events.OrderPlacedItem>());

            _mockRepository.Setup(r => r.GetUserEmailAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync("customer@test.com");

            // Act
            await harness.Bus.Publish(orderPlaced);

            // Assert
            Assert.True(await harness.Consumed.Any<OrderPlacedEvent>());

            _mockRepository.Verify(r => r.AddAsync(
                It.Is<NotificationLog>(log => log.UserId == userId && log.Recipient == "customer@test.com" && log.Message.Contains("99.99")),
                It.IsAny<CancellationToken>()), Times.Once);

            _mockEmailService.Verify(m => m.SendEmailAsync(
                "customer@test.com",
                "ShopEasy - Order Placed Successfully",
                It.Is<string>(msg => msg.Contains("99.99"))), Times.Once);
        }
    }
}
