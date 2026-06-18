using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Cart.Domain.Interfaces;
using Cart.Infrastructure.Data;

namespace Cart.Infrastructure.Repositories
{
    /// <summary>
    /// Implements persistence operations for Shopping Carts.
    /// </summary>
    public class CartRepository : ICartRepository
    {
        private readonly CartDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="CartRepository"/> class.
        /// </summary>
        public CartRepository(CartDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a cart by user ID, including its nested cart items.
        /// </summary>
        public async Task<Domain.Entities.Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        }

        /// <summary>
        /// Saves a new cart.
        /// </summary>
        public async Task AddAsync(Domain.Entities.Cart cart, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(cart);
            await _context.Carts.AddAsync(cart, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Updates an existing cart.
        /// </summary>
        public async Task UpdateAsync(Domain.Entities.Cart cart, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(cart);
            _context.Carts.Update(cart);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Deletes the cart.
        /// </summary>
        public async Task DeleteAsync(Domain.Entities.Cart cart, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(cart);
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
