using System;
using System.Threading;
using System.Threading.Tasks;
using Identity.Domain.Entities;

namespace Identity.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for RefreshToken persistence operations.
    /// </summary>
    public interface IRefreshTokenRepository
    {
        /// <summary>
        /// Retrieves a refresh token by its token value.
        /// </summary>
        Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken);

        /// <summary>
        /// Adds a new refresh token to the repository.
        /// </summary>
        Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken);

        /// <summary>
        /// Updates an existing refresh token.
        /// </summary>
        Task UpdateAsync(RefreshToken refreshToken, CancellationToken cancellationToken);

        /// <summary>
        /// Revokes all active refresh tokens for a user.
        /// </summary>
        Task RevokeAllUserTokensAsync(Guid userId, CancellationToken cancellationToken);
    }
}
