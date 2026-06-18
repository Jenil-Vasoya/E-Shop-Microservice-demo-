using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Delivery.Domain.Interfaces;
using Delivery.Infrastructure.Data;

namespace Delivery.Infrastructure.Repositories
{
    /// <summary>
    /// Implements repository persistence for delivery schedules.
    /// </summary>
    public class DeliveryRepository : IDeliveryRepository
    {
        private readonly DeliveryDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeliveryRepository"/> class.
        /// </summary>
        public DeliveryRepository(DeliveryDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a delivery schedule by its unique identifier.
        /// </summary>
        public async Task<Domain.Entities.Delivery?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Deliveries
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }

        /// <summary>
        /// Retrieves a delivery schedule associated with an order ID.
        /// </summary>
        public async Task<Domain.Entities.Delivery?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
        {
            return await _context.Deliveries
                .FirstOrDefaultAsync(d => d.OrderId == orderId, cancellationToken);
        }

        /// <summary>
        /// Saves a new delivery schedule.
        /// </summary>
        public async Task AddAsync(Domain.Entities.Delivery delivery, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(delivery);
            await _context.Deliveries.AddAsync(delivery, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Updates status or details of an existing delivery schedule.
        /// </summary>
        public async Task UpdateAsync(Domain.Entities.Delivery delivery, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(delivery);
            _context.Deliveries.Update(delivery);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<Guid?> GetOrderUserIdAsync(Guid orderId, CancellationToken cancellationToken)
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

                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    return reader.GetGuid(0);
                }
                return null;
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
