using System;
using System.Threading;
using System.Threading.Tasks;
using Identity.Application.DTOs;

namespace Identity.Application.Interfaces
{
    /// <summary>
    /// Service interface for authentication and user profile management.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Registers a new user and returns authentication tokens.
        /// </summary>
        Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Authenticates user credentials and returns tokens.
        /// </summary>
        Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Refreshes an access token using a refresh token.
        /// </summary>
        Task<AuthResponseDto> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Revokes the specified refresh token, logging out the user.
        /// </summary>
        Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves user profile details.
        /// </summary>
        Task<UserDto> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken);
    }
}
