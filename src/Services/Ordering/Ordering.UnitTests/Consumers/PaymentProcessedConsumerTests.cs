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
using Payment.Domain.Events;
using Xunit;

namespace Ordering.UnitTests.Consumers
{
    public class PaymentProcessedConsumerTests
    {
        private readonly Mock<IOrderService> _mockOrderService;
        private readonly Mock<ILogger<PaymentProcessedConsumer>> _mockPaymentConsumerLogger;

        public PaymentProcessedConsumerTests()
        {
            _mockOrderService = new Mock<IOrderService>();
            _mockPaymentConsumerLogger = new Mock<ILogger<PaymentProcessedConsumer>>();
        }

        [Fact]
        public async Task PaymentProcessedConsumer_ShouldUpdateStatusToPaid_WhenPaymentCompleted()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mockOrderService.Object);
            services.AddSingleton(_mockPaymentConsumerLogger.Object);
            services.AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<PaymentProcessedConsumer>();
            });

            var provider = services.BuildServiceProvider();
            var harness = provider.GetRequiredService<ITestHarness>();
            await harness.Start();

            var orderId = Guid.NewGuid();
            var paymentEvent = new PaymentProcessedEvent(
                Guid.NewGuid(),
                orderId,
                99.99m,
                "Completed",
                "Completed Successfully",
                "CreditCard");

            // Act
            await harness.Bus.Publish(paymentEvent);

            // Assert
            Assert.True(await harness.Consumed.Any<PaymentProcessedEvent>());
            _mockOrderService.Verify(s => s.UpdateOrderStatusAsync(
                It.Is<UpdateOrderStatusRequest>(r => r.OrderId == orderId && r.Status == OrderStatus.Paid),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task PaymentProcessedConsumer_ShouldCancelOrder_WhenPaymentFailed()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddSingleton(_mockOrderService.Object);
            services.AddSingleton(_mockPaymentConsumerLogger.Object);
            services.AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumer<PaymentProcessedConsumer>();
            });

            var provider = services.BuildServiceProvider();
            var harness = provider.GetRequiredService<ITestHarness>();
            await harness.Start();

            var orderId = Guid.NewGuid();
            var paymentEvent = new PaymentProcessedEvent(
                Guid.NewGuid(),
                orderId,
                99.99m,
                "Failed",
                "Declined",
                "CreditCard");

            // Act
            await harness.Bus.Publish(paymentEvent);

            // Assert
            Assert.True(await harness.Consumed.Any<PaymentProcessedEvent>());
            _mockOrderService.Verify(s => s.CancelOrderAsync(
                It.Is<CancelOrderRequest>(r => r.OrderId == orderId && r.Reason == "Payment failed during checkout"),
                Guid.Empty,
                "Admin",
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
