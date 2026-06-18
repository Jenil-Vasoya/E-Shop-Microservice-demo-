using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Data;

namespace Payment.Infrastructure.Repositories
{
    /// <summary>
    /// Implements repository persistence for payments.
    /// </summary>
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentRepository"/> class.
        /// </summary>
        public PaymentRepository(PaymentDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a payment by its unique transaction reference.
        /// </summary>
        public async Task<Domain.Entities.Payment?> GetByTransactionIdAsync(string transactionId, CancellationToken cancellationToken)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.TransactionId == transactionId, cancellationToken);
        }

        /// <summary>
        /// Retrieves a payment by order ID.
        /// </summary>
        public async Task<Domain.Entities.Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == orderId, cancellationToken);
        }

        /// <summary>
        /// Saves a new payment.
        /// </summary>
        public async Task AddAsync(Domain.Entities.Payment payment, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(payment);
            await _context.Payments.AddAsync(payment, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Updates an existing payment.
        /// </summary>
        public async Task UpdateAsync(Domain.Entities.Payment payment, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(payment);
            _context.Payments.Update(payment);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<OrderDbDetails?> GetOrderDetailsAsync(Guid orderId, CancellationToken cancellationToken)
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
                command.CommandText = "SELECT status, total_amount, user_id FROM ordering.orders WHERE id = @orderId LIMIT 1";

                var parameter = command.CreateParameter();
                parameter.ParameterName = "@orderId";
                parameter.Value = orderId;
                command.Parameters.Add(parameter);

                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    return new OrderDbDetails
                    {
                        Status = reader.GetInt32(0),
                        TotalAmount = reader.GetDecimal(1),
                        UserId = reader.GetGuid(2)
                    };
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
