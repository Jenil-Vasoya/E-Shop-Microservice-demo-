using System;
using System.Collections.Generic;
using Notification.Application.DTOs;

namespace Notification.Application.Notifications.Queries.GetNotificationsByUserId
{
    /// <summary>
    /// Query to retrieve notification logs for a specific user.
    /// </summary>
    public class GetNotificationsByUserIdQuery
    {
        public Guid UserId { get; set; }

        public GetNotificationsByUserIdQuery() { }

        public GetNotificationsByUserIdQuery(Guid userId)
        {
            UserId = userId;
        }
    }
}
