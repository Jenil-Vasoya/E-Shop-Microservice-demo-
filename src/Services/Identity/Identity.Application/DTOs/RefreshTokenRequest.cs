using System.ComponentModel.DataAnnotations;

namespace Identity.Application.DTOs
{
    /// <summary>
    /// Request DTO for refreshing authentication tokens.
    /// </summary>
    public class RefreshTokenRequest
    {
        [Required(ErrorMessage = "Token is required.")]
        public string Token { get; set; } = default!;

        [Required(ErrorMessage = "Refresh token is required.")]
        public string RefreshToken { get; set; } = default!;

        public RefreshTokenRequest() { }

        public RefreshTokenRequest(string token, string refreshToken)
        {
            Token = token;
            RefreshToken = refreshToken;
        }
    }
}
