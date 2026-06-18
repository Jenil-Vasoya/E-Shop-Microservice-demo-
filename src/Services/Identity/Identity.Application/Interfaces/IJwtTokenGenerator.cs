using System;
using Identity.Domain.Entities;

namespace Identity.Application.Interfaces
{
    /// <summary>
    /// Service contract for generating JWT access and refresh tokens.
    /// </summary>
    public interface IJwtTokenGenerator
    {
        /// <summary>
        /// Generates a JWT access token for a given user.
        /// </summary>
        string GenerateAccessToken(User user);

        /// <summary>
        /// Generates a secure random refresh token.
        /// </summary>
        string GenerateRefreshToken();
    }
}
