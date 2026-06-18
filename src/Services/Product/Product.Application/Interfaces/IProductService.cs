using System;
using System.Threading;
using System.Threading.Tasks;
using Product.Application.DTOs;

namespace Product.Application.Interfaces
{
    /// <summary>
    /// Service interface for managing product catalog and stock operations.
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Retrieves a paginated list of products matching search/filter criteria.
        /// </summary>
        Task<PagedResultDto<ProductDto>> GetProductsAsync(GetProductsRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a single product by its ID.
        /// </summary>
        Task<ProductDto> GetProductByIdAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>
        /// Creates a new product.
        /// </summary>
        Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Updates an existing product.
        /// </summary>
        Task<ProductDto> UpdateProductAsync(UpdateProductRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Deletes a product.
        /// </summary>
        Task DeleteProductAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>
        /// Updates the stock quantity of a product.
        /// </summary>
        Task<ProductDto> UpdateStockAsync(Guid id, int newQuantity, CancellationToken cancellationToken);

        /// <summary>
        /// Reserves a specific quantity of stock for a product.
        /// </summary>
        Task<ProductDto> ReserveStockAsync(Guid id, int quantity, CancellationToken cancellationToken);
    }
}
