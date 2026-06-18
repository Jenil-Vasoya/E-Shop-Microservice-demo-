using System;

namespace Notification.Application.DTOs
{
    /// <summary>
    /// Represents a sent notification detail.
    /// </summary>
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Type { get; set; } = default!;
        public string Message { get; set; } = default!;
        public string Recipient { get; set; } = default!;
        public DateTime SentAt { get; set; }

        public NotificationDto() { }

        public NotificationDto(Guid id, Guid userId, string type, string message, string recipient, DateTime sentAt)
        {
            Id = id;
            UserId = userId;
            Type = type;
            Message = message;
            Recipient = recipient;
            SentAt = sentAt;
        }
    }
}
