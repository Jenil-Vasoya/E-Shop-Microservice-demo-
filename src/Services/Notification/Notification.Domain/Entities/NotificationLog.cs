using System;

namespace Notification.Domain.Entities
{
    /// <summary>
    /// Represents a log of a dispatched notification.
    /// </summary>
    public class NotificationLog
    {
        /// <summary>
        /// Gets or sets the unique identifier of the notification.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the recipient user identifier.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Gets or sets the notification type (e.g. Email, SMS).
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the content body of the notification.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the destination address (e.g. email address or phone number).
        /// </summary>
        public string Recipient { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the timestamp when the notification was successfully sent.
        /// </summary>
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
