using System;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Delivery.Application.Interfaces;
using Delivery.Infrastructure.Consumers;
using Ordering.Domain.Events;
using Xunit;

namespace Delivery.UnitTests.Consumers
{
    public class OrderCancelledConsumerTests
    {
        private readonly Mock<IDeliveryService> _mockDeliveryService;
        private readonly Mock<ILogger<OrderCancelledConsumer>> _mockCancelledLogger;

        public OrderCancelledConsumerTests()
        {
            _mockDeliveryService = new Mock<IDeliveryService>();
            _mockCancelledLogger = new Mock<ILogger<OrderCancelledConsumer>>();
        }

        [Fact]
        public async Task OrderCancelledConsumer_ShouldCancelDelivery_WhenOrderCancelled()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mockDeliveryService.Object);
            services.AddSingleton(_mockCancelledLogger.Object);
            services.AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<OrderCancelledConsumer>();
            });

            var provider = services.BuildServiceProvider();
            var harness = provider.GetRequiredService<ITestHarness>();
            await harness.Start();

            var orderId = Guid.NewGuid();
            var cancelledEvent = new OrderCancelledEvent(
                orderId,
                Guid.NewGuid(),
                "Customer requested cancellation");

            // Act
            await harness.Bus.Publish(cancelledEvent);

            // Assert
            Assert.True(await harness.Consumed.Any<OrderCancelledEvent>());
            _mockDeliveryService.Verify(s => s.CancelDeliveryAsync(orderId, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
