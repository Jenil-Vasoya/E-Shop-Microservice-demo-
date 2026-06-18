using System;
using System.Threading;
using System.Threading.Tasks;

namespace Ordering.Application.Interfaces
{
    /// <summary>
    /// Contract for synchronous HTTP calls to the Product Service.
    /// </summary>
    public interface IProductClient
    {
        /// <summary>
        /// Retrieves the current stock quantity of a product.
        /// </summary>
        Task<int> GetProductStockAsync(Guid productId, CancellationToken cancellationToken);

        /// <summary>
        /// Reserves stock for a product.
        /// </summary>
        Task ReserveStockAsync(Guid productId, int quantity, CancellationToken cancellationToken);

        /// <summary>
        /// Restores stock or sets new stock quantity for a product.
        /// </summary>
        Task UpdateStockAsync(Guid productId, int newQuantity, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves the price and active status of a product.
        /// </summary>
        Task<(decimal Price, bool IsActive)> GetProductPriceAndStatusAsync(Guid productId, CancellationToken cancellationToken);
    }
}
