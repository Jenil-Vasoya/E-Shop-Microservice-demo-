using System;
using System.Threading.Tasks;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using Product.Application.Interfaces;
using Product.Grpc;
using NexusBridge.Shared.Exceptions;

namespace Product.API.Services
{
    [Authorize]
    public class ProductGrpcService : ProductGrpc.ProductGrpcBase
    {
        private readonly IProductService _productService;

        public ProductGrpcService(IProductService productService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
        }

        public override async Task<ProductResponse> GetProduct(GetProductRequest request, ServerCallContext context)
        {
            try
            {
                if (!Guid.TryParse(request.ProductId, out var productId))
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid product ID format."));
                }

                var product = await _productService.GetProductByIdAsync(productId, context.CancellationToken);
                
                return new ProductResponse
                {
                    Id = product.Id.ToString(),
                    CategoryId = product.CategoryId.ToString(),
                    Name = product.Name,
                    Description = product.Description ?? string.Empty,
                    Sku = product.Sku,
                    Price = (double)product.Price,
                    StockQuantity = product.StockQuantity,
                    ImageUrl = product.ImageUrl ?? string.Empty,
                    IsActive = product.IsActive
                };
            }
            catch (AppException ex) when (ex.ErrorType == ErrorType.NotFound)
            {
                throw new RpcException(new Status(StatusCode.NotFound, ex.Message));
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<StockResponse> ReserveStock(ReserveStockRequest request, ServerCallContext context)
        {
            try
            {
                if (!Guid.TryParse(request.ProductId, out var productId))
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid product ID format."));
                }

                var product = await _productService.ReserveStockAsync(productId, request.Quantity, context.CancellationToken);
                
                return new StockResponse
                {
                    Success = true,
                    NewQuantity = product.StockQuantity,
                    Message = "Stock successfully reserved."
                };
            }
            catch (AppException ex) when (ex.ErrorType == ErrorType.NotFound)
            {
                throw new RpcException(new Status(StatusCode.NotFound, ex.Message));
            }
            catch (AppException ex) when (ex.ErrorType == ErrorType.BadRequest)
            {
                throw new RpcException(new Status(StatusCode.FailedPrecondition, ex.Message));
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<StockResponse> UpdateStock(UpdateStockRequest request, ServerCallContext context)
        {
            try
            {
                if (!Guid.TryParse(request.ProductId, out var productId))
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid product ID format."));
                }

                var product = await _productService.UpdateStockAsync(productId, request.NewQuantity, context.CancellationToken);
                
                return new StockResponse
                {
                    Success = true,
                    NewQuantity = product.StockQuantity,
                    Message = "Stock successfully updated."
                };
            }
            catch (AppException ex) when (ex.ErrorType == ErrorType.NotFound)
            {
                throw new RpcException(new Status(StatusCode.NotFound, ex.Message));
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }
    }
}
