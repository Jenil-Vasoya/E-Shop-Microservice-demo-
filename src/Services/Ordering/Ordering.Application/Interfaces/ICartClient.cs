using System;
using System.Threading;
using System.Threading.Tasks;
using Ordering.Application.DTOs;

namespace Ordering.Application.Interfaces
{
    /// <summary>
    /// Contract for synchronous HTTP calls to the Cart Service.
    /// </summary>
    public interface ICartClient
    {
        /// <summary>
        /// Retrieves the shopping cart of a specific user.
        /// </summary>
        Task<CartDto?> GetCartByUserIdAsync(Guid userId, CancellationToken cancellationToken);

        /// <summary>
        /// Empties the shopping cart of a specific user.
        /// </summary>
        Task ClearCartByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    }
}
