using System;
using System.Threading;
using System.Threading.Tasks;
using Cart.Application.DTOs;
using Cart.Application.Interfaces;
using Grpc.Core;
using Product.Grpc;

namespace Cart.Infrastructure.Grpc
{
    /// <summary>
    /// gRPC implementation to communicate with the Product Service catalog.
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
        /// Interrogates product validation DTO by ID via gRPC.
        /// </summary>
        public async Task<ProductValidationDto?> GetProductByIdAsync(Guid productId, CancellationToken cancellationToken)
        {
            try
            {
                var request = new GetProductRequest { ProductId = productId.ToString() };
                var response = await _grpcClient.GetProductAsync(request, headers: GetMetadataWithAuthHeader(), cancellationToken: cancellationToken);

                return new ProductValidationDto(
                    Guid.Parse(response.Id),
                    Guid.Parse(response.CategoryId),
                    response.Name,
                    response.Description,
                    response.Sku,
                    (decimal)response.Price,
                    response.StockQuantity,
                    response.ImageUrl,
                    response.IsActive
                );
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
            {
                return null;
            }
            catch (RpcException ex)
            {
                throw new Exception($"Failed to retrieve product via gRPC: {ex.Status.Detail}", ex);
            }
        }
    }
}
