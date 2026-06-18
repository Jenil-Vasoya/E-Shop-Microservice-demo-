using System.Threading;
using System.Threading.Tasks;

namespace Payment.Application.Interfaces
{
    /// <summary>
    /// Contract for publishing payment events.
    /// </summary>
    public interface IEventPublisher
    {
        /// <summary>
        /// Publishes an event to the message broker.
        /// </summary>
        Task PublishAsync<T>(T @event, string routingKey, CancellationToken cancellationToken) where T : class;
    }
}
