using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using Cart.Application.DTOs;
using Cart.Application.Services;
using Cart.Domain.Entities;
using Cart.Domain.Interfaces;
using Cart.Application.Interfaces;
using ShopEasy.Shared.Exceptions;

namespace Cart.UnitTests.Services
{
    public class CartServiceTests
    {
        private readonly Mock<ICartRepository> _mockCartRepository;
        private readonly Mock<IProductClient> _mockProductClient;
        private readonly CartService _cartService;

        public CartServiceTests()
        {
            _mockCartRepository = new Mock<ICartRepository>();
            _mockProductClient = new Mock<IProductClient>();

            _cartService = new CartService(
                _mockCartRepository.Object,
                _mockProductClient.Object);
        }

        [Fact]
        public async Task GetCartByUserId_ShouldReturnEmptyCart_WhenCartDoesNotExist()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _mockCartRepository.Setup(r => r.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Domain.Entities.Cart)null);

            // Act
            var result = await _cartService.GetCartByUserIdAsync(userId, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.UserId);
            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalAmount);
        }

        [Fact]
        public async Task AddToCart_ShouldAddNewItem_WhenCartIsEmpty()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var productDto = new ProductValidationDto(productId, Guid.NewGuid(), "Laptop", "Laptop desc", "LAP-01", 1000m, 10, "http://image.url", true);

            _mockProductClient.Setup(c => c.GetProductByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(productDto);
            _mockCartRepository.Setup(r => r.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Domain.Entities.Cart)null);

            // Act
            var result = await _cartService.AddToCartAsync(userId, productId, 2, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result.Items);
            Assert.Equal(2000m, result.TotalAmount);
            _mockCartRepository.Verify(r => r.AddAsync(It.Is<Domain.Entities.Cart>(c => c.UserId == userId), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task AddToCart_ShouldThrowAppException_WhenStockIsInsufficient()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var productDto = new ProductValidationDto(productId, Guid.NewGuid(), "Laptop", "Laptop desc", "LAP-01", 1000m, 5, "http://image.url", true);

            _mockProductClient.Setup(c => c.GetProductByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(productDto);
            _mockCartRepository.Setup(r => r.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Domain.Entities.Cart)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<AppException>(() => _cartService.AddToCartAsync(userId, productId, 10, CancellationToken.None));
            Assert.Equal(ErrorType.BadRequest, exception.ErrorType);
        }
    }
}
