using System.Threading;
using System.Threading.Tasks;

namespace Delivery.Application.Interfaces
{
    /// <summary>
    /// Contract for publishing delivery events.
    /// </summary>
    public interface IEventPublisher
    {
        /// <summary>
        /// Publishes an event to the message broker.
        /// </summary>
        Task PublishAsync<T>(T @event, string routingKey, CancellationToken cancellationToken) where T : class;
    }
}
