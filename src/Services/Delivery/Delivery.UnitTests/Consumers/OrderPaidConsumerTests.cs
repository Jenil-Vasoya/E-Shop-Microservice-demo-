using System;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Delivery.Application.DTOs;
using Delivery.Application.Interfaces;
using Delivery.Infrastructure.Consumers;
using Ordering.Domain.Events;
using Xunit;

namespace Delivery.UnitTests.Consumers
{
    public class OrderPaidConsumerTests
    {
        private readonly Mock<IDeliveryService> _mockDeliveryService;
        private readonly Mock<ILogger<OrderPaidConsumer>> _mockPaidLogger;

        public OrderPaidConsumerTests()
        {
            _mockDeliveryService = new Mock<IDeliveryService>();
            _mockPaidLogger = new Mock<ILogger<OrderPaidConsumer>>();
        }

        [Fact]
        public async Task OrderPaidConsumer_ShouldScheduleDelivery_WhenOrderPaid()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mockDeliveryService.Object);
            services.AddSingleton(_mockPaidLogger.Object);
            services.AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<OrderPaidConsumer>();
            });

            var provider = services.BuildServiceProvider();
            var harness = provider.GetRequiredService<ITestHarness>();
            await harness.Start();

            var orderId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var paidEvent = new OrderPaidEvent(
                orderId,
                userId,
                "123 Street Address",
                150.00m);

            // Act
            await harness.Bus.Publish(paidEvent);

            // Assert
            Assert.True(await harness.Consumed.Any<OrderPaidEvent>());
            var expectedRecipient = $"Customer (User {userId.ToString()[..6]})";
            _mockDeliveryService.Verify(s => s.ScheduleDeliveryAsync(
                It.Is<ScheduleDeliveryRequest>(r => r.OrderId == orderId && r.RecipientName == expectedRecipient && r.ShippingAddress == "123 Street Address"),
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
