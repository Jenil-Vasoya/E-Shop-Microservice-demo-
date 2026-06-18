namespace Identity.Application.DTOs
{
    /// <summary>
    /// Data Transfer Object returned upon successful login or token refresh.
    /// </summary>
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public UserDto User { get; set; } = default!;

        public AuthResponseDto() { }

        public AuthResponseDto(string accessToken, string refreshToken, UserDto user)
        {
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            User = user;
        }
    }
}
