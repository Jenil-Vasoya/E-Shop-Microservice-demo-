using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Notification.Application.DTOs;

namespace Notification.Application.Interfaces
{
    /// <summary>
    /// Service interface for retrieving notifications.
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Retrieves all notification history logs for a user.
        /// </summary>
        Task<IEnumerable<NotificationDto>> GetNotificationsByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    }
}
