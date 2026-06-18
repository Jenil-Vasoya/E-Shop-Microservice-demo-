using System;

namespace Identity.Domain.Entities
{
    /// <summary>
    /// Represents a refresh token associated with a user for token-based authentication.
    /// </summary>
    public class RefreshToken
    {
        /// <summary>
        /// Gets or sets the unique identifier of the refresh token.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who owns this token.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Gets or sets the refresh token value.
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the expiration date and time of the refresh token.
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the refresh token has been revoked.
        /// </summary>
        public bool IsRevoked { get; set; } = false;

        /// <summary>
        /// Gets or sets the timestamp when the refresh token was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets a value indicating whether the refresh token has expired.
        /// </summary>
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

        /// <summary>
        /// Gets a value indicating whether the refresh token is active (not expired and not revoked).
        /// </summary>
        public bool IsActive => !IsRevoked && !IsExpired;

        /// <summary>
        /// Gets or sets the navigation property for the user.
        /// </summary>
        public User? User { get; set; }
    }
}
