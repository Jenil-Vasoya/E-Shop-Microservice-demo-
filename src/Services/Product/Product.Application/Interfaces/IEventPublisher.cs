using System.Threading;
using System.Threading.Tasks;

namespace Product.Application.Interfaces
{
    /// <summary>
    /// Service contract for publishing messages/events to the message broker.
    /// </summary>
    public interface IEventPublisher
    {
        /// <summary>
        /// Publishes an event to the message broker.
        /// </summary>
        /// <typeparam name="T">The type of the event.</typeparam>
        /// <param name="event">The event object.</param>
        /// <param name="routingKey">The routing key for the topic exchange.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task PublishAsync<T>(T @event, string routingKey, CancellationToken cancellationToken) where T : class;
    }
}
