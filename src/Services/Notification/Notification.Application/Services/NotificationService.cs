using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Notification.Domain.Interfaces;
using Notification.Application.DTOs;
using Notification.Application.Interfaces;

namespace Notification.Application.Services
{
    /// <summary>
    /// Implementation of the <see cref="INotificationService"/> interface.
    /// Accesses notification logs repository directly.
    /// </summary>
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationService"/> class.
        /// </summary>
        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository ?? throw new ArgumentNullException(nameof(notificationRepository));
        }

        /// <inheritdoc />
        public async Task<IEnumerable<NotificationDto>> GetNotificationsByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            var logs = await _notificationRepository.GetByUserIdAsync(userId, cancellationToken);
            return logs.Select(log => new NotificationDto(
                log.Id,
                log.UserId,
                log.Type,
                log.Message,
                log.Recipient,
                log.SentAt)).ToList();
        }
    }
}
