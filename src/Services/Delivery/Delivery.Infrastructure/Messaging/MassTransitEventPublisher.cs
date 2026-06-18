using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using Delivery.Application.Interfaces;

namespace Delivery.Infrastructure.Messaging
{
    /// <summary>
    /// Implementation of <see cref="IEventPublisher"/> using MassTransit.
    /// Bridges the application interface to the MassTransit infrastructure.
    /// </summary>
    public class MassTransitEventPublisher : IEventPublisher
    {
        private readonly IPublishEndpoint _publishEndpoint;

        /// <summary>
        /// Initializes a new instance of the <see cref="MassTransitEventPublisher"/> class.
        /// </summary>
        public MassTransitEventPublisher(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        /// <inheritdoc />
        public async Task PublishAsync<T>(T @event, string routingKey, CancellationToken cancellationToken) where T : class
        {
            await _publishEndpoint.Publish(@event, cancellationToken);
        }
    }
}
