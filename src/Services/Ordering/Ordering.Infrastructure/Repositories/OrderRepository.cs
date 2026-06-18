using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entities;
using Ordering.Domain.Interfaces;
using Ordering.Infrastructure.Data;

namespace Ordering.Infrastructure.Repositories
{
    /// <summary>
    /// Implements repository operations and transaction management for Orders.
    /// </summary>
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderingDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderRepository"/> class.
        /// </summary>
        public OrderRepository(OrderingDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves an order by ID, loading items.
        /// </summary>
        public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        }

        /// <summary>
        /// Retrieves all orders placed by a user.
        /// </summary>
        public async Task<IEnumerable<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Persists a new order.
        /// </summary>
        public async Task AddAsync(Order order, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(order);
            await _context.Orders.AddAsync(order, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Updates an existing order.
        /// </summary>
        public async Task UpdateAsync(Order order, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(order);
            _context.Orders.Update(order);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Wraps operations in an Entity Framework Core transaction block.
        /// </summary>
        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(action);

            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    await action();
                    await transaction.CommitAsync(cancellationToken);
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        /// <inheritdoc />
        public async Task<bool> IsDeliveryStartedAsync(Guid orderId, CancellationToken cancellationToken)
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
                command.CommandText = "SELECT status FROM delivery.deliveries WHERE order_id = @orderId LIMIT 1";

                var parameter = command.CreateParameter();
                parameter.ParameterName = "@orderId";
                parameter.Value = orderId;
                command.Parameters.Add(parameter);

                var result = await command.ExecuteScalarAsync(cancellationToken);
                if (result == null || result == DBNull.Value)
                {
                    return false;
                }

                var statusValue = Convert.ToInt32(result);
                return statusValue == 1 || statusValue == 2;
            }
            finally
            {
                if (!alreadyOpen)
                {
                    await connection.CloseAsync();
                }
            }
        }
    }
}
