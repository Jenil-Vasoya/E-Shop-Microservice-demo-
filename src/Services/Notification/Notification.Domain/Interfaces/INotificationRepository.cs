using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Notification.Domain.Entities;

namespace Notification.Domain.Interfaces
{
    /// <summary>
    /// Repository contract for Notification logging.
    /// </summary>
    public interface INotificationRepository
    {
        /// <summary>
        /// Retrieves all notifications logged for a specific user.
        /// </summary>
        Task<IEnumerable<NotificationLog>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

        /// <summary>
        /// Logs a new dispatched notification.
        /// </summary>
        Task AddAsync(NotificationLog log, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves the user's email address by user ID.
        /// </summary>
        Task<string?> GetUserEmailAsync(Guid userId, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves the user ID associated with an order ID.
        /// </summary>
        Task<Guid?> GetUserIdByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
    }
}
