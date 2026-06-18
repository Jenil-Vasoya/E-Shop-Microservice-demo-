using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Cart.Application.Interfaces;
using Cart.Grpc;
using Grpc.Core;

namespace Cart.API.Services
{
    [Authorize]
    public class CartGrpcService : CartGrpc.CartGrpcBase
    {
        private readonly ICartService _cartService;

        public CartGrpcService(ICartService cartService)
        {
            _cartService = cartService ?? throw new ArgumentNullException(nameof(cartService));
        }

        public override async Task<CartResponse> GetCart(GetCartRequest request, ServerCallContext context)
        {
            try
            {
                if (!Guid.TryParse(request.UserId, out var userId))
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid user ID format."));
                }

                var cart = await _cartService.GetCartByUserIdAsync(userId, context.CancellationToken);

                var response = new CartResponse
                {
                    Id = cart.Id?.ToString() ?? string.Empty,
                    UserId = cart.UserId.ToString(),
                    TotalAmount = (double)cart.TotalAmount,
                    CreatedAt = cart.CreatedAt?.ToString("o") ?? string.Empty,
                    UpdatedAt = cart.UpdatedAt?.ToString("o") ?? string.Empty
                };

                if (cart.Items != null)
                {
                    response.Items.AddRange(cart.Items.Select(item => new CartItemResponse
                    {
                        Id = item.Id.ToString(),
                        ProductId = item.ProductId.ToString(),
                        ProductName = item.ProductName,
                        UnitPrice = (double)item.UnitPrice,
                        Quantity = item.Quantity,
                        ImageUrl = item.ImageUrl ?? string.Empty,
                        AddedAt = item.AddedAt.ToString("o")
                    }));
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<ClearCartResponse> ClearCart(ClearCartRequest request, ServerCallContext context)
        {
            try
            {
                if (!Guid.TryParse(request.UserId, out var userId))
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid user ID format."));
                }

                await _cartService.ClearCartAsync(userId, context.CancellationToken);

                return new ClearCartResponse
                {
                    Success = true,
                    Message = "Cart cleared successfully."
                };
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }
    }
}
