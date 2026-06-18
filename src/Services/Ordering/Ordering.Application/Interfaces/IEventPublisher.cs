using System.Threading;
using System.Threading.Tasks;

namespace Ordering.Application.Interfaces
{
    /// <summary>
    /// Contract for publishing events/messages to the RabbitMQ broker.
    /// </summary>
    public interface IEventPublisher
    {
        /// <summary>
        /// Publishes an event to the message broker.
        /// </summary>
        Task PublishAsync<T>(T @event, string routingKey, CancellationToken cancellationToken) where T : class;
    }
}
