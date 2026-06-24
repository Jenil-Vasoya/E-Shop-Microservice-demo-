using System;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Ordering.Application.DTOs;
using Ordering.Application.Interfaces;
using Ordering.Domain.Enums;
using Ordering.Infrastructure.Consumers;
using Delivery.Domain.Events;
using Xunit;

namespace Ordering.UnitTests.Consumers
{
    public class DeliveryStatusUpdatedConsumerTests
    {
        private readonly Mock<IOrderService> _mockOrderService;
        private readonly Mock<ILogger<DeliveryStatusUpdatedConsumer>> _mockDeliveryConsumerLogger;

        public DeliveryStatusUpdatedConsumerTests()
        {
            _mockOrderService = new Mock<IOrderService>();
            _mockDeliveryConsumerLogger = new Mock<ILogger<DeliveryStatusUpdatedConsumer>>();
        }

        [Fact]
        public async Task DeliveryStatusUpdatedConsumer_ShouldUpdateStatusToShipped_WhenInTransit()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mockOrderService.Object);
            services.AddSingleton(_mockDeliveryConsumerLogger.Object);
            services.AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<DeliveryStatusUpdatedConsumer>();
            });

            var provider = services.BuildServiceProvider();
            var harness = provider.GetRequiredService<ITestHarness>();
            await harness.Start();

            var orderId = Guid.NewGuid();
            var deliveryEvent = new DeliveryStatusUpdatedEvent(
                Guid.NewGuid(),
                orderId,
                "InTransit",
                DateTime.UtcNow,
                "123 Main St, New York, NY");

            // Act
            await harness.Bus.Publish(deliveryEvent);

            // Assert
            Assert.True(await harness.Consumed.Any<DeliveryStatusUpdatedEvent>());
            _mockOrderService.Verify(s => s.UpdateOrderStatusAsync(
                It.Is<UpdateOrderStatusRequest>(r => r.OrderId == orderId && r.Status == OrderStatus.Shipped),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeliveryStatusUpdatedConsumer_ShouldUpdateStatusToDelivered_WhenDelivered()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mockOrderService.Object);
            services.AddSingleton(_mockDeliveryConsumerLogger.Object);
            services.AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<DeliveryStatusUpdatedConsumer>();
            });

            var provider = services.BuildServiceProvider();
            var harness = provider.GetRequiredService<ITestHarness>();
            await harness.Start();

            var orderId = Guid.NewGuid();
            var deliveryEvent = new DeliveryStatusUpdatedEvent(
                Guid.NewGuid(),
                orderId,
                "Delivered",
                DateTime.UtcNow,
                "123 Main St, New York, NY");

            // Act
            await harness.Bus.Publish(deliveryEvent);

            // Assert
            Assert.True(await harness.Consumed.Any<DeliveryStatusUpdatedEvent>());
            _mockOrderService.Verify(s => s.UpdateOrderStatusAsync(
                It.Is<UpdateOrderStatusRequest>(r => r.OrderId == orderId && r.Status == OrderStatus.Delivered),
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
