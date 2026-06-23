using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using Product.Application.DTOs;
using Product.Application.Services;
using Product.Application.Interfaces;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using Product.Domain.Events;
using ShopEasy.Shared.Exceptions;

namespace Product.UnitTests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<ICategoryRepository> _mockCategoryRepository;
        private readonly Mock<IEventPublisher> _mockEventPublisher;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockCategoryRepository = new Mock<ICategoryRepository>();
            _mockEventPublisher = new Mock<IEventPublisher>();

            _productService = new ProductService(
                _mockProductRepository.Object,
                _mockCategoryRepository.Object,
                _mockEventPublisher.Object);
        }

        [Fact]
        public async Task GetProductById_ShouldReturnProduct_WhenProductExists()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var product = new Domain.Entities.Product
            {
                Id = productId,
                CategoryId = Guid.NewGuid(),
                Name = "Test Product",
                Sku = "TEST-SKU",
                Price = 19.99m,
                StockQuantity = 10,
                IsActive = true
            };
            _mockProductRepository.Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);

            // Act
            var result = await _productService.GetProductByIdAsync(productId, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(productId, result.Id);
            Assert.Equal("Test Product", result.Name);
        }

        [Fact]
        public async Task GetProductById_ShouldThrowNotFoundException_WhenProductDoesNotExist()
        {
            // Arrange
            var productId = Guid.NewGuid();
            _mockProductRepository.Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Domain.Entities.Product)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<AppException>(() => _productService.GetProductByIdAsync(productId, CancellationToken.None));
            Assert.Equal(ErrorType.NotFound, exception.ErrorType);
        }

        [Fact]
        public async Task CreateProduct_ShouldCreateProductAndPublishEvent_WhenRequestIsValid()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var category = new Category { Id = categoryId, Name = "Electronics" };
            var request = new CreateProductRequest
            {
                CategoryId = categoryId,
                Name = "Laptop",
                Description = "High end laptop",
                Sku = "LAPTOP-01",
                Price = 999.99m,
                StockQuantity = 50,
                ImageUrl = "http://image.url"
            };

            _mockCategoryRepository.Setup(r => r.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);
            _mockProductRepository.Setup(r => r.GetBySkuAsync(request.Sku, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Domain.Entities.Product)null);

            // Act
            var result = await _productService.CreateProductAsync(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Laptop", result.Name);
            Assert.Equal("LAPTOP-01", result.Sku);

            _mockProductRepository.Verify(r => r.AddAsync(It.Is<Domain.Entities.Product>(p => p.Sku == request.Sku), It.IsAny<CancellationToken>()), Times.Once);
            _mockEventPublisher.Verify(p => p.PublishAsync(
                It.Is<ProductStockUpdatedEvent>(e => e.Sku == "LAPTOP-01" && e.NewStockQuantity == 50),
                "product.stock.updated",
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ReserveStock_ShouldDecreaseStockQuantity_WhenStockIsAvailable()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var product = new Domain.Entities.Product
            {
                Id = productId,
                Name = "Laptop",
                Sku = "LAP-01",
                StockQuantity = 10,
                IsActive = true
            };

            _mockProductRepository.Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);

            // Act
            var result = await _productService.ReserveStockAsync(productId, 3, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(7, result.StockQuantity);

            _mockProductRepository.Verify(r => r.UpdateAsync(It.Is<Domain.Entities.Product>(p => p.StockQuantity == 7), It.IsAny<CancellationToken>()), Times.Once);
            _mockEventPublisher.Verify(p => p.PublishAsync(
                It.Is<ProductStockUpdatedEvent>(e => e.NewStockQuantity == 7),
                "product.stock.updated",
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
