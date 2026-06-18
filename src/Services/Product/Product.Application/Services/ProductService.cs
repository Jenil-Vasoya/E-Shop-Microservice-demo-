using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using Product.Domain.Events;
using Product.Application.DTOs;
using Product.Application.Interfaces;
using NexusBridge.Shared.Exceptions;

namespace Product.Application.Services
{
    /// <summary>
    /// Implementation of the <see cref="IProductService"/> interface.
    /// Executes repository and publishing commands directly without MediatR.
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IEventPublisher _eventPublisher;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductService"/> class.
        /// </summary>
        public ProductService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IEventPublisher eventPublisher)
        {
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            _eventPublisher = eventPublisher ?? throw new ArgumentNullException(nameof(eventPublisher));
        }

        /// <inheritdoc />
        public async Task<PagedResultDto<ProductDto>> GetProductsAsync(GetProductsRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var (products, totalCount) = await _productRepository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                request.CategoryId,
                request.MinPrice,
                request.MaxPrice,
                request.Search,
                cancellationToken);

            var items = products.Select(p => new ProductDto(
                p.Id,
                p.CategoryId,
                p.Name,
                p.Description,
                p.Sku,
                p.Price,
                p.StockQuantity,
                p.ImageUrl,
                p.IsActive,
                p.CreatedAt,
                p.UpdatedAt));

            return new PagedResultDto<ProductDto>(items, totalCount, request.PageNumber, request.PageSize);
        }

        /// <inheritdoc />
        public async Task<ProductDto> GetProductByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                throw new AppException(ErrorType.NotFound, $"Product with ID {id} does not exist.", "PRODUCT_NOT_FOUND");
            }

            return new ProductDto(
                product.Id,
                product.CategoryId,
                product.Name,
                product.Description,
                product.Sku,
                product.Price,
                product.StockQuantity,
                product.ImageUrl,
                product.IsActive,
                product.CreatedAt,
                product.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
            if (category == null)
            {
                throw new AppException(ErrorType.NotFound, $"Category with ID {request.CategoryId} does not exist.", "CATEGORY_NOT_FOUND");
            }

            var existingSku = await _productRepository.GetBySkuAsync(request.Sku, cancellationToken);
            if (existingSku != null)
            {
                throw new AppException(ErrorType.Conflict, $"Product with SKU '{request.Sku}' already exists.", "SKU_ALREADY_EXISTS");
            }

            var product = new Domain.Entities.Product
            {
                Id = Guid.NewGuid(),
                CategoryId = request.CategoryId,
                Name = request.Name,
                Description = request.Description,
                Sku = request.Sku,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                ImageUrl = request.ImageUrl,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _productRepository.AddAsync(product, cancellationToken);

            try
            {
                var stockEvent = new ProductStockUpdatedEvent(product.Id, product.Sku, product.StockQuantity);
                await _eventPublisher.PublishAsync(stockEvent, "product.stock.updated", cancellationToken);
            }
            catch
            {
                // Fail-safe wrapper for RabbitMQ
            }

            return new ProductDto(
                product.Id,
                product.CategoryId,
                product.Name,
                product.Description,
                product.Sku,
                product.Price,
                product.StockQuantity,
                product.ImageUrl,
                product.IsActive,
                product.CreatedAt,
                product.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<ProductDto> UpdateProductAsync(UpdateProductRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
            if (product == null)
            {
                throw new AppException(ErrorType.NotFound, $"Product with ID {request.Id} does not exist.", "PRODUCT_NOT_FOUND");
            }

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
            if (category == null)
            {
                throw new AppException(ErrorType.NotFound, $"Category with ID {request.CategoryId} does not exist.", "CATEGORY_NOT_FOUND");
            }

            var existingSku = await _productRepository.GetBySkuAsync(request.Sku, cancellationToken);
            if (existingSku != null && existingSku.Id != product.Id)
            {
                throw new AppException(ErrorType.Conflict, $"Product with SKU '{request.Sku}' already exists.", "SKU_ALREADY_EXISTS");
            }

            var stockChanged = product.StockQuantity != request.StockQuantity;

            product.CategoryId = request.CategoryId;
            product.Name = request.Name;
            product.Description = request.Description;
            product.Sku = request.Sku;
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.ImageUrl = request.ImageUrl;
            product.IsActive = request.IsActive;
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product, cancellationToken);

            if (stockChanged)
            {
                try
                {
                    var stockEvent = new ProductStockUpdatedEvent(product.Id, product.Sku, product.StockQuantity);
                    await _eventPublisher.PublishAsync(stockEvent, "product.stock.updated", cancellationToken);
                }
                catch
                {
                    // Fail-safe wrapper for RabbitMQ
                }
            }

            return new ProductDto(
                product.Id,
                product.CategoryId,
                product.Name,
                product.Description,
                product.Sku,
                product.Price,
                product.StockQuantity,
                product.ImageUrl,
                product.IsActive,
                product.CreatedAt,
                product.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task DeleteProductAsync(Guid id, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                throw new AppException(ErrorType.NotFound, $"Product with ID {id} does not exist.", "PRODUCT_NOT_FOUND");
            }

            await _productRepository.DeleteAsync(product, cancellationToken);
        }

        /// <inheritdoc />
        public async Task<ProductDto> UpdateStockAsync(Guid id, int newQuantity, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                throw new AppException(ErrorType.NotFound, $"Product with ID {id} does not exist.", "PRODUCT_NOT_FOUND");
            }

            var stockChanged = product.StockQuantity != newQuantity;
            product.StockQuantity = newQuantity;
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product, cancellationToken);

            if (stockChanged)
            {
                try
                {
                    var stockEvent = new ProductStockUpdatedEvent(product.Id, product.Sku, product.StockQuantity);
                    await _eventPublisher.PublishAsync(stockEvent, "product.stock.updated", cancellationToken);
                }
                catch
                {
                    // Fail-safe wrapper for RabbitMQ
                }
            }

            return new ProductDto(
                product.Id,
                product.CategoryId,
                product.Name,
                product.Description,
                product.Sku,
                product.Price,
                product.StockQuantity,
                product.ImageUrl,
                product.IsActive,
                product.CreatedAt,
                product.UpdatedAt);
        }

        /// <inheritdoc />
        public async Task<ProductDto> ReserveStockAsync(Guid id, int quantity, CancellationToken cancellationToken)
        {
            if (quantity <= 0)
            {
                throw new AppException(ErrorType.BadRequest, "Reservation quantity must be greater than zero.", "INVALID_QUANTITY");
            }

            var product = await _productRepository.GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                throw new AppException(ErrorType.NotFound, $"Product with ID {id} does not exist.", "PRODUCT_NOT_FOUND");
            }

            if (!product.IsActive)
            {
                throw new AppException(ErrorType.BadRequest, $"Product with ID {id} is inactive.", "PRODUCT_INACTIVE");
            }

            if (product.StockQuantity < quantity)
            {
                throw new AppException(ErrorType.BadRequest, $"Insufficient stock for product '{product.Name}'. Available: {product.StockQuantity}, Requested: {quantity}.", "INSUFFICIENT_STOCK");
            }

            product.StockQuantity -= quantity;
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product, cancellationToken);

            try
            {
                var stockEvent = new ProductStockUpdatedEvent(product.Id, product.Sku, product.StockQuantity);
                await _eventPublisher.PublishAsync(stockEvent, "product.stock.updated", cancellationToken);
            }
            catch
            {
                // Fail-safe wrapper for RabbitMQ
            }

            return new ProductDto(
                product.Id,
                product.CategoryId,
                product.Name,
                product.Description,
                product.Sku,
                product.Price,
                product.StockQuantity,
                product.ImageUrl,
                product.IsActive,
                product.CreatedAt,
                product.UpdatedAt);
        }
    }
}
