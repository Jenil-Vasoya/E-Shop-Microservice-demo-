using System;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using Ordering.Application.Interfaces;
using Product.Grpc;

namespace Ordering.Infrastructure.Grpc
{
    /// <summary>
    /// gRPC implementation to interface with the Product Service.
    /// </summary>
    public class ProductClient : IProductClient
    {
        private readonly ProductGrpc.ProductGrpcClient _grpcClient;
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductClient"/> class.
        /// </summary>
        public ProductClient(ProductGrpc.ProductGrpcClient grpcClient, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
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
        /// Fetches current product stock from Product Service via gRPC.
        /// </summary>
        public async Task<int> GetProductStockAsync(Guid productId, CancellationToken cancellationToken)
        {
            try
            {
                var request = new GetProductRequest { ProductId = productId.ToString() };
                var response = await _grpcClient.GetProductAsync(request, headers: GetMetadataWithAuthHeader(), cancellationToken: cancellationToken);
                return response.StockQuantity;
            }
            catch (RpcException ex)
            {
                throw new Exception($"Failed to retrieve product stock via gRPC: {ex.Status.Detail}", ex);
            }
        }

        /// <summary>
        /// Reserves stock by reducing product quantity via gRPC.
        /// </summary>
        public async Task ReserveStockAsync(Guid productId, int quantity, CancellationToken cancellationToken)
        {
            try
            {
                var request = new ReserveStockRequest
                {
                    ProductId = productId.ToString(),
                    Quantity = quantity
                };
                var response = await _grpcClient.ReserveStockAsync(request, headers: GetMetadataWithAuthHeader(), cancellationToken: cancellationToken);
                if (!response.Success)
                {
                    throw new Exception($"Failed to reserve stock: {response.Message}");
                }
            }
            catch (RpcException ex)
            {
                throw new Exception($"Failed to reserve stock via gRPC: {ex.Status.Detail}", ex);
            }
        }

        /// <summary>
        /// Updates stock by overriding product stock quantity via gRPC.
        /// </summary>
        public async Task UpdateStockAsync(Guid productId, int newQuantity, CancellationToken cancellationToken)
        {
            try
            {
                var request = new UpdateStockRequest
                {
                    ProductId = productId.ToString(),
                    NewQuantity = newQuantity
                };
                var response = await _grpcClient.UpdateStockAsync(request, headers: GetMetadataWithAuthHeader(), cancellationToken: cancellationToken);
                if (!response.Success)
                {
                    throw new Exception($"Failed to update stock: {response.Message}");
                }
            }
            catch (RpcException ex)
            {
                throw new Exception($"Failed to update stock via gRPC: {ex.Status.Detail}", ex);
            }
        }

        /// <inheritdoc />
        public async Task<(decimal Price, bool IsActive)> GetProductPriceAndStatusAsync(Guid productId, CancellationToken cancellationToken)
        {
            try
            {
                var request = new GetProductRequest { ProductId = productId.ToString() };
                var response = await _grpcClient.GetProductAsync(request, headers: GetMetadataWithAuthHeader(), cancellationToken: cancellationToken);
                return (Convert.ToDecimal(response.Price), response.IsActive);
            }
            catch (RpcException ex)
            {
                throw new Exception($"Failed to retrieve product details via gRPC: {ex.Status.Detail}", ex);
            }
        }
    }
}
