using System;
using System.Threading;
using System.Threading.Tasks;
using Cart.Application.DTOs;

namespace Cart.Application.Interfaces
{
    /// <summary>
    /// Service interface for shopping cart operations.
    /// </summary>
    public interface ICartService
    {
        /// <summary>
        /// Retrieves a shopping cart by user ID.
        /// </summary>
        Task<CartDto> GetCartByUserIdAsync(Guid userId, CancellationToken cancellationToken);

        /// <summary>
        /// Adds a product to the user's shopping cart.
        /// </summary>
        Task<CartDto> AddToCartAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken);

        /// <summary>
        /// Updates the quantity of a product in the user's shopping cart.
        /// </summary>
        Task<CartDto> UpdateCartItemQuantityAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken);

        /// <summary>
        /// Removes a product from the user's shopping cart.
        /// </summary>
        Task<CartDto> RemoveFromCartAsync(Guid userId, Guid productId, CancellationToken cancellationToken);

        /// <summary>
        /// Clears all items in the user's shopping cart.
        /// </summary>
        Task<CartDto> ClearCartAsync(Guid userId, CancellationToken cancellationToken);
    }
}
