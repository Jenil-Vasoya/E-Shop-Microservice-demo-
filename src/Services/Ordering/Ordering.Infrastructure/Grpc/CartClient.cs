using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cart.Grpc;
using Grpc.Core;
using Ordering.Application.DTOs;
using Ordering.Application.Interfaces;

namespace Ordering.Infrastructure.Grpc
{
    /// <summary>
    /// gRPC implementation to communicate with the Cart Service.
    /// </summary>
    public class CartClient : ICartClient
    {
        private readonly CartGrpc.CartGrpcClient _grpcClient;
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="CartClient"/> class.
        /// </summary>
        public CartClient(CartGrpc.CartGrpcClient grpcClient, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        {
            _grpcClient = grpcClient ?? throw new ArgumentNullException(nameof(grpcClient));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        private Metadata GetMetadataWithAuthHeader()
        {
            var headers = new Metadata();
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                var authHeader = httpContext.Request.Headers["Authorization"].ToString();
                if (!string.IsNullOrEmpty(authHeader))
                {
                    headers.Add("Authorization", authHeader);
                }
            }
            return headers;
        }

        /// <summary>
        /// Retrieves the shopping cart of a specific user via gRPC.
        /// </summary>
        public async Task<CartDto?> GetCartByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            try
            {
                var request = new GetCartRequest { UserId = userId.ToString() };
                var response = await _grpcClient.GetCartAsync(request, headers: GetMetadataWithAuthHeader(), cancellationToken: cancellationToken);

                return new CartDto(
                    string.IsNullOrEmpty(response.Id) ? null : Guid.Parse(response.Id),
                    Guid.Parse(response.UserId),
                    response.Items.Select(item => new CartItemDto(
                        Guid.Parse(item.Id),
                        Guid.Parse(item.ProductId),
                        item.ProductName,
                        (decimal)item.UnitPrice,
                        item.Quantity,
                        item.ImageUrl,
                        DateTime.Parse(item.AddedAt)
                    )),
                    (decimal)response.TotalAmount,
                    string.IsNullOrEmpty(response.CreatedAt) ? null : DateTime.Parse(response.CreatedAt),
                    string.IsNullOrEmpty(response.UpdatedAt) ? null : DateTime.Parse(response.UpdatedAt)
                );
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
            {
                return null;
            }
            catch (RpcException ex)
            {
                throw new Exception($"Failed to retrieve cart via gRPC: {ex.Status.Detail}", ex);
            }
        }

        /// <summary>
        /// Empties the shopping cart of a specific user via gRPC.
        /// </summary>
        public async Task ClearCartByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            try
            {
                var request = new ClearCartRequest { UserId = userId.ToString() };
                var response = await _grpcClient.ClearCartAsync(request, headers: GetMetadataWithAuthHeader(), cancellationToken: cancellationToken);
                if (!response.Success)
                {
                    throw new Exception($"Failed to clear cart: {response.Message}");
                }
            }
            catch (RpcException ex)
            {
                throw new Exception($"Failed to clear cart via gRPC: {ex.Status.Detail}", ex);
            }
        }
    }
}
