using System.ComponentModel.DataAnnotations;

namespace Identity.Application.DTOs
{
    /// <summary>
    /// Request DTO for logging out a user.
    /// </summary>
    public class LogoutRequest
    {
        [Required(ErrorMessage = "Refresh token is required.")]
        public string RefreshToken { get; set; } = default!;

        public LogoutRequest() { }

        public LogoutRequest(string refreshToken)
        {
            RefreshToken = refreshToken;
        }
    }
}
