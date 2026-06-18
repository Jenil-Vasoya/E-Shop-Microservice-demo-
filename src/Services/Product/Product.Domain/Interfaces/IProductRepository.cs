using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Product.Domain.Entities;

namespace Product.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for Product persistence operations.
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>
        /// Retrieves a product by its unique identifier.
        /// </summary>
        Task<Entities.Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a product by its SKU.
        /// </summary>
        Task<Entities.Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves products with pagination, category filter, price range, and name search.
        /// </summary>
        Task<(IEnumerable<Entities.Product> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            Guid? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            string? search,
            CancellationToken cancellationToken);

        /// <summary>
        /// Adds a new product to the repository.
        /// </summary>
        Task AddAsync(Entities.Product product, CancellationToken cancellationToken);

        /// <summary>
        /// Updates an existing product.
        /// </summary>
        Task UpdateAsync(Entities.Product product, CancellationToken cancellationToken);

        /// <summary>
        /// Deletes a product from the repository.
        /// </summary>
        Task DeleteAsync(Entities.Product product, CancellationToken cancellationToken);
    }
}
