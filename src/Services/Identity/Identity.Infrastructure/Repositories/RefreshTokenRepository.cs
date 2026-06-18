using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.Infrastructure.Data;

namespace Identity.Infrastructure.Repositories
{
    /// <summary>
    /// Implements persistence operations for Refresh Tokens.
    /// </summary>
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly IdentityDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="RefreshTokenRepository"/> class.
        /// </summary>
        public RefreshTokenRepository(IdentityDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a refresh token by its string value.
        /// </summary>
        public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken)
        {
            return await _context.RefreshTokens
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Token == token, cancellationToken);
        }

        /// <summary>
        /// Persists a new refresh token.
        /// </summary>
        public async Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(refreshToken);
            await _context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Updates an existing refresh token.
        /// </summary>
        public async Task UpdateAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(refreshToken);
            _context.RefreshTokens.Update(refreshToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Revokes all active refresh tokens for a specific user.
        /// </summary>
        public async Task RevokeAllUserTokensAsync(Guid userId, CancellationToken cancellationToken)
        {
            var activeTokens = await _context.RefreshTokens
                .Where(r => r.UserId == userId && !r.IsRevoked)
                .ToListAsync(cancellationToken);

            foreach (var token in activeTokens)
            {
                token.IsRevoked = true;
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
