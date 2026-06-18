using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Notification.Domain.Entities;
using Notification.Domain.Interfaces;
using Notification.Infrastructure.Data;

namespace Notification.Infrastructure.Repositories
{
    /// <summary>
    /// Implements repository persistence for notification logs.
    /// </summary>
    public class NotificationRepository : INotificationRepository
    {
        private readonly NotificationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationRepository"/> class.
        /// </summary>
        public NotificationRepository(NotificationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves notification logs for a specific user.
        /// </summary>
        public async Task<IEnumerable<NotificationLog>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.NotificationLogs
                .Where(log => log.UserId == userId)
                .OrderByDescending(log => log.SentAt)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Saves a new notification log entry.
        /// </summary>
        public async Task AddAsync(NotificationLog log, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(log);
            await _context.NotificationLogs.AddAsync(log, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<string?> GetUserEmailAsync(Guid userId, CancellationToken cancellationToken)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync<string?>(async () =>
            {
                var connection = _context.Database.GetDbConnection();
                var alreadyOpen = connection.State == System.Data.ConnectionState.Open;
                if (!alreadyOpen)
                {
                    await connection.OpenAsync(cancellationToken);
                }

                try
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = "SELECT email FROM identity.users WHERE id = @userId LIMIT 1";

                    var parameter = command.CreateParameter();
                    parameter.ParameterName = "@userId";
                    parameter.Value = userId;
                    command.Parameters.Add(parameter);

                    var result = await command.ExecuteScalarAsync(cancellationToken);
                    return result?.ToString();
                }
                finally
                {
                    if (!alreadyOpen)
                    {
                        await connection.CloseAsync();
                    }
                }
            });
        }

        /// <inheritdoc />
        public async Task<Guid?> GetUserIdByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync<Guid?>(async () =>
            {
                var connection = _context.Database.GetDbConnection();
                var alreadyOpen = connection.State == System.Data.ConnectionState.Open;
                if (!alreadyOpen)
                {
                    await connection.OpenAsync(cancellationToken);
                }

                try
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = "SELECT user_id FROM ordering.orders WHERE id = @orderId LIMIT 1";

                    var parameter = command.CreateParameter();
                    parameter.ParameterName = "@orderId";
                    parameter.Value = orderId;
                    command.Parameters.Add(parameter);

                    var result = await command.ExecuteScalarAsync(cancellationToken);
                    if (result == null || result == DBNull.Value)
                    {
                        return null;
                    }
                    return Guid.Parse(result.ToString()!);
                }
                finally
                {
                    if (!alreadyOpen)
                    {
                        await connection.CloseAsync();
                    }
                }
            });
        }
    }
}
