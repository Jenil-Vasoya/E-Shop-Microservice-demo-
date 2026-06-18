using System;
using System.Threading;
using System.Threading.Tasks;

namespace Cart.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for Cart persistence operations.
    /// </summary>
    public interface ICartRepository
    {
        /// <summary>
        /// Retrieves a shopping cart by user ID, including its items.
        /// </summary>
        Task<Entities.Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

        /// <summary>
        /// Persists a new shopping cart.
        /// </summary>
        Task AddAsync(Entities.Cart cart, CancellationToken cancellationToken);

        /// <summary>
        /// Updates an existing shopping cart (e.g. adding, updating, or deleting items).
        /// </summary>
        Task UpdateAsync(Entities.Cart cart, CancellationToken cancellationToken);

        /// <summary>
        /// Deletes the shopping cart.
        /// </summary>
        Task DeleteAsync(Entities.Cart cart, CancellationToken cancellationToken);
    }
}
