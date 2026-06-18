using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Cart.Application.Interfaces;
using Cart.Application.DTOs;

namespace Cart.API.Controllers
{
    /// <summary>
    /// API Controller for managing user shopping carts.
    /// </summary>
    [ApiController]
    [Route("cart")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CartController"/> class.
        /// </summary>
        public CartController(ICartService cartService)
        {
            _cartService = cartService ?? throw new ArgumentNullException(nameof(cartService));
        }

        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Valid user ID claim is missing from token.");
            }
            return userId;
        }

        /// <summary>
        /// Retrieves the current authenticated user's shopping cart.
        /// </summary>
        /// <response code="200">Returns the shopping cart.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpGet]
        [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var result = await _cartService.GetCartByUserIdAsync(userId, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Adds a product to the user's shopping cart.
        /// </summary>
        /// <response code="200">Product successfully added to the cart.</response>
        /// <response code="400">If invalid quantity, product not found, inactive or out of stock.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpPost("items")]
        [ProducesResponseType(typeof(CartDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddItem([FromBody] AddItemRequest request, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var result = await _cartService.AddToCartAsync(userId, request.ProductId, request.Quantity, cancellationToken);
            return CreatedAtAction(nameof(Get), null, result);
        }

        /// <summary>
        /// Updates the quantity of a product in the user's shopping cart.
        /// </summary>
        /// <response code="200">Cart item quantity successfully updated.</response>
        /// <response code="400">If invalid quantity, product not found, inactive or out of stock.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpPut("items")]
        [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateItemQuantity([FromBody] UpdateItemQuantityRequest request, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var result = await _cartService.UpdateCartItemQuantityAsync(userId, request.ProductId, request.Quantity, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Removes a product from the user's shopping cart.
        /// </summary>
        /// <response code="200">Product successfully removed from the cart.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpDelete("items/{productId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RemoveItem([FromRoute] Guid productId, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            await _cartService.RemoveFromCartAsync(userId, productId, cancellationToken);
            return NoContent();
        }

        /// <summary>
        /// Clears all items in the user's shopping cart.
        /// </summary>
        /// <response code="200">Cart successfully cleared.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Clear(CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            await _cartService.ClearCartAsync(userId, cancellationToken);
            return NoContent();
        }
    }
}
