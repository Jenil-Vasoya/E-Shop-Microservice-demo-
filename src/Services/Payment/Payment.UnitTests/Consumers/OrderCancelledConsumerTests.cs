using System;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Ordering.Domain.Events;
using Payment.Application.DTOs;
using Payment.Application.Interfaces;
using Payment.Infrastructure.Consumers;
using Xunit;

namespace Payment.UnitTests.Consumers
{
    public class OrderCancelledConsumerTests
    {
        private readonly Mock<IPaymentService> _mockPaymentService;
        private readonly Mock<ILogger<OrderCancelledConsumer>> _mockConsumerLogger;

        public OrderCancelledConsumerTests()
        {
            _mockPaymentService = new Mock<IPaymentService>();
            _mockConsumerLogger = new Mock<ILogger<OrderCancelledConsumer>>();
        }

        [Fact]
        public async Task OrderCancelledConsumer_ShouldInitiateRefund_WhenOrderCancelled()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mockPaymentService.Object);
            services.AddSingleton(_mockConsumerLogger.Object);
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
                "Customer Cancelled");

            // Act
            await harness.Bus.Publish(cancelledEvent);

            // Assert
            Assert.True(await harness.Consumed.Any<OrderCancelledEvent>());
            _mockPaymentService.Verify(s => s.RefundPaymentAsync(
                It.Is<RefundPaymentRequest>(r => r.OrderId == orderId && r.Reason == "Order cancelled by customer or payment failure"),
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
