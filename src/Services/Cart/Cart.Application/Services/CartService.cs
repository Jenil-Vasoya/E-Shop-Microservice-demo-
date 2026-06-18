using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cart.Domain.Entities;
using Cart.Domain.Interfaces;
using Cart.Application.DTOs;
using Cart.Application.Interfaces;
using NexusBridge.Shared.Exceptions;

namespace Cart.Application.Services
{
    /// <summary>
    /// Implementation of the <see cref="ICartService"/> interface.
    /// Accesses the cart database and calls the Product Service via ProductClient directly.
    /// </summary>
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductClient _productClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="CartService"/> class.
        /// </summary>
        public CartService(ICartRepository cartRepository, IProductClient productClient)
        {
            _cartRepository = cartRepository ?? throw new ArgumentNullException(nameof(cartRepository));
            _productClient = productClient ?? throw new ArgumentNullException(nameof(productClient));
        }

        /// <inheritdoc />
        public async Task<CartDto> GetCartByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
            if (cart == null)
            {
                return new CartDto(
                    null,
                    userId,
                    Enumerable.Empty<CartItemDto>(),
                    0,
                    null,
                    null);
            }

            return MapToDto(cart);
        }

        /// <inheritdoc />
        public async Task<CartDto> AddToCartAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken)
        {
            if (quantity <= 0)
            {
                throw new AppException(ErrorType.BadRequest, "Quantity must be greater than zero.", "INVALID_QUANTITY");
            }

            var product = await _productClient.GetProductByIdAsync(productId, cancellationToken);
            if (product == null)
            {
                throw new AppException(ErrorType.NotFound, $"Product with ID {productId} does not exist.", "PRODUCT_NOT_FOUND");
            }

            if (!product.IsActive)
            {
                throw new AppException(ErrorType.BadRequest, "Product is currently inactive and cannot be added to cart.", "PRODUCT_INACTIVE");
            }

            var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
            var isNewCart = false;

            if (cart == null)
            {
                cart = new Domain.Entities.Cart
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Items = new List<CartItem>()
                };
                isNewCart = true;
            }

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            var targetQuantity = quantity;

            if (existingItem != null)
            {
                targetQuantity += existingItem.Quantity;
            }

            if (product.StockQuantity < targetQuantity)
            {
                throw new AppException(ErrorType.BadRequest, $"Insufficient stock. Requested: {targetQuantity}, Available: {product.StockQuantity}.", "INSUFFICIENT_STOCK");
            }

            if (existingItem != null)
            {
                existingItem.Quantity = targetQuantity;
                existingItem.UnitPrice = product.Price;
            }
            else
            {
                var cartItem = new CartItem
                {
                    Id = Guid.NewGuid(),
                    CartId = cart.Id,
                    ProductId = productId,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl,
                    AddedAt = DateTime.UtcNow
                };
                cart.Items.Add(cartItem);
            }

            cart.UpdatedAt = DateTime.UtcNow;

            if (isNewCart)
            {
                await _cartRepository.AddAsync(cart, cancellationToken);
            }
            else
            {
                await _cartRepository.UpdateAsync(cart, cancellationToken);
            }

            return MapToDto(cart);
        }

        /// <inheritdoc />
        public async Task<CartDto> UpdateCartItemQuantityAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
            if (cart == null)
            {
                throw new AppException(ErrorType.NotFound, $"Cart for user {userId} does not exist.", "CART_NOT_FOUND");
            }

            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item == null)
            {
                throw new AppException(ErrorType.NotFound, $"Product with ID {productId} is not in the cart.", "CART_ITEM_NOT_FOUND");
            }

            if (quantity <= 0)
            {
                cart.Items.Remove(item);
            }
            else
            {
                var product = await _productClient.GetProductByIdAsync(productId, cancellationToken);
                if (product == null)
                {
                    throw new AppException(ErrorType.NotFound, $"Product with ID {productId} does not exist.", "PRODUCT_NOT_FOUND");
                }

                if (!product.IsActive)
                {
                    throw new AppException(ErrorType.BadRequest, "Product is currently inactive and cannot be in the cart.", "PRODUCT_INACTIVE");
                }

                if (product.StockQuantity < quantity)
                {
                    throw new AppException(ErrorType.BadRequest, $"Insufficient stock. Requested: {quantity}, Available: {product.StockQuantity}.", "INSUFFICIENT_STOCK");
                }

                item.Quantity = quantity;
                item.UnitPrice = product.Price;
            }

            if (cart.Items.Count == 0)
            {
                await _cartRepository.DeleteAsync(cart, cancellationToken);
                return new CartDto(
                    null,
                    userId,
                    Enumerable.Empty<CartItemDto>(),
                    0,
                    null,
                    null);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.UpdateAsync(cart, cancellationToken);

            return MapToDto(cart);
        }

        /// <inheritdoc />
        public async Task<CartDto> RemoveFromCartAsync(Guid userId, Guid productId, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
            if (cart == null)
            {
                throw new AppException(ErrorType.NotFound, $"Cart for user {userId} does not exist.", "CART_NOT_FOUND");
            }

            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                cart.Items.Remove(item);
                if (cart.Items.Count == 0)
                {
                    await _cartRepository.DeleteAsync(cart, cancellationToken);
                    return new CartDto(
                        null,
                        userId,
                        Enumerable.Empty<CartItemDto>(),
                        0,
                        null,
                        null);
                }
                else
                {
                    cart.UpdatedAt = DateTime.UtcNow;
                    await _cartRepository.UpdateAsync(cart, cancellationToken);
                }
            }

            return MapToDto(cart);
        }

        public async Task<CartDto> ClearCartAsync(Guid userId, CancellationToken cancellationToken)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
            if (cart != null)
            {
                await _cartRepository.DeleteAsync(cart, cancellationToken);
            }

            return new CartDto(
                null,
                userId,
                Enumerable.Empty<CartItemDto>(),
                0,
                null,
                null);
        }

        private static CartDto MapToDto(Domain.Entities.Cart cart)
        {
            var itemsDto = cart.Items.Select(i => new CartItemDto(
                i.Id,
                i.ProductId,
                i.ProductName,
                i.UnitPrice,
                i.Quantity,
                i.ImageUrl,
                i.AddedAt)).ToList();

            var totalAmount = itemsDto.Sum(i => i.UnitPrice * i.Quantity);

            return new CartDto(
                cart.Id,
                cart.UserId,
                itemsDto,
                totalAmount,
                cart.CreatedAt,
                cart.UpdatedAt);
        }
    }
}
