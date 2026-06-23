using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Product.Application.DTOs;
using Product.Application.Interfaces;
using ShopEasy.Shared.Exceptions;

namespace Product.API.Controllers
{
    /// <summary>
    /// API Controller for managing product catalog and inventory.
    /// </summary>
    [ApiController]
    [Route("products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductsController"/> class.
        /// </summary>
        public ProductsController(IProductService productService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
        }

        /// <summary>
        /// Retrieves products with pagination, category filter, price filter, and text search.
        /// </summary>
        /// <response code="200">Products retrieved successfully.</response>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(PagedResultDto<ProductDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get([FromQuery] GetProductsRequest request, CancellationToken cancellationToken)
        {
            Response.Headers.Append("X-Server-Name", Environment.MachineName);
            var result = await _productService.GetProductsAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a product by its ID.
        /// </summary>
        /// <response code="200">Product found and returned.</response>
        /// <response code="404">Product not found.</response>
        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            Response.Headers.Append("X-Server-Name", Environment.MachineName);
            var result = await _productService.GetProductByIdAsync(id, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new product in the catalog.
        /// </summary>
        /// <response code="201">Product successfully created.</response>
        /// <response code="400">If validation fails.</response>
        /// <response code="401">If user is unauthorized.</response>
        [HttpPost]
        [Authorize(Policy = Product.Domain.Constants.AuthPolicies.RequireAdminRole)]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
        {
            var result = await _productService.CreateProductAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        /// <summary>
        /// Updates product details.
        /// </summary>
        /// <response code="200">Product successfully updated.</response>
        /// <response code="400">If validation fails.</response>
        /// <response code="404">Product not found.</response>
        [HttpPut]
        [Authorize(Policy = Product.Domain.Constants.AuthPolicies.RequireAdminRole)]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
        {
            var result = await _productService.UpdateProductAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Deletes a product.
        /// </summary>
        /// <response code="204">Product successfully deleted.</response>
        /// <response code="404">Product not found.</response>
        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Product.Domain.Constants.AuthPolicies.RequireAdminRole)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            await _productService.DeleteProductAsync(id, cancellationToken);
            return NoContent();
        }

        /// <summary>
        /// Updates the stock quantity of a product.
        /// </summary>
        /// <response code="200">Stock successfully updated.</response>
        /// <response code="404">Product not found.</response>
        [HttpPut("stock")]
        [Authorize(Policy = Product.Domain.Constants.AuthPolicies.RequireAdminRole)]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStock([FromBody] UpdateProductStockRequest request, CancellationToken cancellationToken)
        {
            var result = await _productService.UpdateStockAsync(request.ProductId, request.NewQuantity, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Reserves stock for ordering.
        /// </summary>
        /// <response code="200">Stock successfully reserved.</response>
        /// <response code="400">If insufficient stock or validation fails.</response>
        /// <response code="404">Product not found.</response>
        [HttpPost("reserve")]
        [Authorize]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ReserveStock([FromBody] ReserveProductStockRequest request, CancellationToken cancellationToken)
        {
            var result = await _productService.ReserveStockAsync(request.ProductId, request.Quantity, cancellationToken);
            return Ok(result);
        }
    }
}
