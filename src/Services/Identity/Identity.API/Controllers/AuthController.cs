using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Identity.Application.DTOs;
using Identity.Application.Interfaces;

namespace Identity.API.Controllers
{
    /// <summary>
    /// API Controller for authentication and user management.
    /// </summary>
    [ApiController]
    [Route("identity/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthController"/> class.
        /// </summary>
        public AuthController(IAuthService authService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        }

        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="request">User registration details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Authentication tokens and user profile.</returns>
        /// <response code="200">User successfully registered.</response>
        /// <response code="400">If invalid input or email already registered.</response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
        {
            var result = await _authService.RegisterAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Authenticates an existing user.
        /// </summary>
        /// <param name="request">Login credentials.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Authentication tokens and user profile.</returns>
        /// <response code="200">User successfully authenticated.</response>
        /// <response code="400">If invalid credentials.</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            var result = await _authService.LoginAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Refreshes an access token using a refresh token.
        /// </summary>
        /// <param name="request">Refresh token details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>New access and refresh tokens.</returns>
        /// <response code="200">Token successfully refreshed.</response>
        /// <response code="400">If token is expired or invalid.</response>
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var result = await _authService.RefreshAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Logs out the user by revoking the refresh token.
        /// </summary>
        /// <param name="request">Logout parameters containing the refresh token.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>No Content response.</returns>
        /// <response code="204">Successfully logged out.</response>
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request, CancellationToken cancellationToken)
        {
            await _authService.LogoutAsync(request, cancellationToken);
            return NoContent();
        }

        /// <summary>
        /// Gets the current authenticated user's profile.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated user's details.</returns>
        /// <response code="200">Profile retrieved successfully.</response>
        /// <response code="401">Unauthorized request.</response>
        /// <response code="404">User profile not found.</response>
        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var result = await _authService.GetCurrentUserAsync(userId, cancellationToken);
            return Ok(result);
        }
    }
}
