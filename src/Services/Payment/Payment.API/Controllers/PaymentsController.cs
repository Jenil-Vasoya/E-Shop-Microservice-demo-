using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.DTOs;
using Payment.Application.Interfaces;

namespace Payment.API.Controllers
{
    /// <summary>
    /// API Controller for processing and managing payments.
    /// </summary>
    [ApiController]
    [Route("payments")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentsController"/> class.
        /// </summary>
        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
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
        /// Processes a payment transaction for a customer order.
        /// </summary>
        /// <response code="200">Payment successfully processed (Completed or Failed).</response>
        /// <response code="400">If invalid input parameters.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpPost]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Process([FromBody] ProcessPaymentRequest request, CancellationToken cancellationToken)
        {
            var result = await _paymentService.ProcessPaymentAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Refunds a completed payment transaction.
        /// </summary>
        /// <response code="200">Payment successfully refunded.</response>
        /// <response code="400">If payment not found or already refunded.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpPost("refund")]
        [Authorize(Policy = Payment.Domain.Constants.AuthPolicies.RequireAdminRole)]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refund([FromBody] RefundPaymentRequest request, CancellationToken cancellationToken)
        {
            var result = await _paymentService.RefundPaymentAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves payment details by order identifier.
        /// </summary>
        /// <response code="200">Returns payment details.</response>
        /// <response code="400">If payment not found.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpGet("order/{orderId:guid}")]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByOrderId([FromRoute] Guid orderId, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var role = GetUserRole();
            var result = await _paymentService.GetPaymentByOrderIdAsync(orderId, userId, role, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves payment details by transaction identifier.
        /// </summary>
        /// <response code="200">Returns payment details.</response>
        /// <response code="400">If payment not found.</response>
        /// <response code="401">Unauthorized request.</response>
        [HttpGet("transaction/{transactionId}")]
        [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByTransactionId([FromRoute] string transactionId, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var role = GetUserRole();
            var result = await _paymentService.GetPaymentByTransactionIdAsync(transactionId, userId, role, cancellationToken);
            return Ok(result);
        }
    }
}
