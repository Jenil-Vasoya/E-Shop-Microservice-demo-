using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Delivery.Domain.Enums;
using Delivery.Application.DTOs;
using Delivery.Application.Interfaces;

namespace Delivery.API.Controllers
{
    /// <summary>
    /// API Controller for scheduling and tracking package deliveries.
    /// </summary>
    [ApiController]
    [Route("deliveries")]
    [Authorize]
    public class DeliveriesController : ControllerBase
    {
        private readonly IDeliveryService _deliveryService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeliveriesController"/> class.
        /// </summary>
        public DeliveriesController(IDeliveryService deliveryService)
        {
            _deliveryService = deliveryService ?? throw new ArgumentNullException(nameof(deliveryService));
        }

        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Valid user ID claim is missing from token.");
            }
            return userId;
        }

        private string GetUserRole()
        {
            return User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? string.Empty;
        }

        /// <summary>
        /// Schedules a new shipment delivery.
        /// </summary>
        /// <response code="200">Delivery successfully scheduled.</response>
        ///     <response code="400">If invalid input parameters.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpPost]
        [Authorize(Policy = Delivery.Domain.Constants.AuthPolicies.RequireAdminRole)]
        [ProducesResponseType(typeof(DeliveryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Schedule([FromBody] ScheduleDeliveryRequest request, CancellationToken cancellationToken)
        {
            var result = await _deliveryService.ScheduleDeliveryAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Updates the status of an ongoing delivery shipment.
        /// </summary>
        /// <response code="200">Delivery status successfully updated.</response>
        /// <response code="400">If delivery record not found.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpPut("status")]
        [Authorize(Policy = Delivery.Domain.Constants.AuthPolicies.RequireAdminRole)]
        [ProducesResponseType(typeof(DeliveryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateDeliveryStatusRequest request, CancellationToken cancellationToken)
        {
            var result = await _deliveryService.UpdateDeliveryStatusAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves delivery tracking details by order ID.
        /// </summary>
        /// <response code="200">Returns delivery details.</response>
        /// <response code="400">If delivery schedule not found.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpGet("order/{orderId:guid}")]
        [ProducesResponseType(typeof(DeliveryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByOrderId([FromRoute] Guid orderId, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var role = GetUserRole();
            var result = await _deliveryService.GetDeliveryByOrderIdAsync(orderId, userId, role, cancellationToken);
            return Ok(result);
        }
    }
}
