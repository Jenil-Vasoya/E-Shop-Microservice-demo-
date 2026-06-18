using System.ComponentModel.DataAnnotations;

namespace Identity.Infrastructure.Configurations
{
    /// <summary>
    /// Configuration options for JSON Web Token generation.
    /// </summary>
    public class JwtSettings
    {
        /// <summary>
        /// Gets or sets the configuration section name.
        /// </summary>
        public const string SectionName = "JwtSettings";

        /// <summary>
        /// Gets or sets the secret key used for signing JWTs.
        /// </summary>
        [Required]
        [MinLength(16, ErrorMessage = "Secret key must be at least 16 characters long.")]
        public string Secret { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the expected token issuer.
        /// </summary>
        [Required]
        public string Issuer { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the expected token audience.
        /// </summary>
        [Required]
        public string Audience { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the access token expiry duration in minutes.
        /// </summary>
        [Range(1, 1440, ErrorMessage = "Expiration duration must be between 1 and 1440 minutes.")]
        public int ExpirationInMinutes { get; set; } = 60;
    }
}
