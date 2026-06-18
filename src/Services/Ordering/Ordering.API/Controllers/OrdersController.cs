using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ordering.Domain.Enums;
using Ordering.Application.DTOs;
using Ordering.Application.Interfaces;

namespace Ordering.API.Controllers
{
    /// <summary>
    /// API Controller for managing customer orders.
    /// </summary>
    [ApiController]
    [Route("orders")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrdersController"/> class.
        /// </summary>
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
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

        private string GetUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        /// <summary>
        /// Places a new order using the items in the current user's shopping cart.
        /// </summary>
        ///     <response code="200">Order successfully created.</response>
        /// <response code="400">If cart is empty or product is out of stock.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpPost]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] CreateOrderBody body, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var request = new CreateOrderRequest(userId, body.ShippingAddress, body.BillingAddress);
            var result = await _orderService.CreateOrderAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves details of an order by its identifier.
        /// </summary>
        /// <response code="200">Returns the order details.</response>
        /// <response code="400">Order not found.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var role = GetUserRole();
            var result = await _orderService.GetOrderByIdAsync(id, userId, role, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the order history for the authenticated user.
        /// </summary>
        /// <response code="200">Returns list of orders.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpGet("user")]
        [HttpGet("history")]
        [ProducesResponseType(typeof(IEnumerable<OrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByUserId(CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var result = await _orderService.GetOrdersByUserIdAsync(userId, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Cancels an order and restores reserved stock levels.
        /// </summary>
        /// <response code="200">Order successfully cancelled.</response>
        /// <response code="400">If order not found or already processed/shipped.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpPost("cancel")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Cancel([FromBody] CancelOrderRequest request, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var role = GetUserRole();
            var result = await _orderService.CancelOrderAsync(request, userId, role, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Updates the status of an order (Admin/System endpoint).
        /// </summary>
        /// <response code="200">Order status successfully updated.</response>
        /// <response code="400">Order not found.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpPut("status")]
        [Authorize(Policy = Ordering.Domain.Constants.AuthPolicies.RequireAdminRole)]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateOrderStatusRequest request, CancellationToken cancellationToken)
        {
            var result = await _orderService.UpdateOrderStatusAsync(request, cancellationToken);
            return Ok(result);
        }
    }

    /// <summary>
    /// Request model for order creation body.
    /// </summary>
    public class CreateOrderBody
    {
        public string ShippingAddress { get; set; } = default!;
        public string BillingAddress { get; set; } = default!;

        public CreateOrderBody() { }

        public CreateOrderBody(string shippingAddress, string billingAddress)
        {
            ShippingAddress = shippingAddress;
            BillingAddress = billingAddress;
        }
    }
}
