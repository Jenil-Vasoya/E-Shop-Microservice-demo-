using System;
using System.Threading;
using System.Threading.Tasks;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.Application.DTOs;
using Identity.Application.Interfaces;
using NexusBridge.Shared.Exceptions;

namespace Identity.Application.Services
{
    /// <summary>
    /// Implementation of the <see cref="IAuthService"/> interface.
    /// Handles user login, registration, and refresh token validation directly.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthService"/> class.
        /// </summary>
        public AuthService(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _refreshTokenRepository = refreshTokenRepository ?? throw new ArgumentNullException(nameof(refreshTokenRepository));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            _jwtTokenGenerator = jwtTokenGenerator ?? throw new ArgumentNullException(nameof(jwtTokenGenerator));
        }

        /// <inheritdoc />
        public async Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (existingUser != null)
            {
                throw new AppException(ErrorType.Conflict, $"User with email {request.Email} already exists.", "USER_ALREADY_EXISTS");
            }

            var passwordHash = _passwordHasher.HashPassword(request.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                PasswordHash = passwordHash,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Role = Identity.Domain.Constants.Roles.User,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user, cancellationToken);

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);
            var refreshTokenValue = _jwtTokenGenerator.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = refreshTokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            };

            await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

            var userDto = new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role, user.IsActive);
            return new AuthResponseDto(accessToken, refreshTokenValue, userDto);
        }

        /// <inheritdoc />
        public async Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null || !user.IsActive || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new AppException(ErrorType.BadRequest, "Invalid email or password.", "INVALID_CREDENTIALS");
            }

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);
            var refreshTokenValue = _jwtTokenGenerator.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = refreshTokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            };

            await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

            var userDto = new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role, user.IsActive);
            return new AuthResponseDto(accessToken, refreshTokenValue, userDto);
        }

        /// <inheritdoc />
        public async Task<AuthResponseDto> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);
            if (existingToken == null || !existingToken.IsActive)
            {
                throw new AppException(ErrorType.BadRequest, "Invalid or expired refresh token.", "INVALID_REFRESH_TOKEN");
            }

            var user = await _userRepository.GetByIdAsync(existingToken.UserId, cancellationToken);
            if (user == null || !user.IsActive)
            {
                throw new AppException(ErrorType.NotFound, "User associated with this token is inactive or not found.", "USER_NOT_FOUND");
            }

            existingToken.IsRevoked = true;
            await _refreshTokenRepository.UpdateAsync(existingToken, cancellationToken);

            var newAccessToken = _jwtTokenGenerator.GenerateAccessToken(user);
            var newRefreshTokenValue = _jwtTokenGenerator.GenerateRefreshToken();

            var newRefreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = newRefreshTokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            };

            await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);

            var userDto = new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role, user.IsActive);
            return new AuthResponseDto(newAccessToken, newRefreshTokenValue, userDto);
        }

        /// <inheritdoc />
        public async Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);
            if (refreshToken != null)
            {
                refreshToken.IsRevoked = true;
                await _refreshTokenRepository.UpdateAsync(refreshToken, cancellationToken);
            }
        }

        /// <inheritdoc />
        public async Task<UserDto> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null || !user.IsActive)
            {
                throw new AppException(ErrorType.NotFound, "User not found or is inactive.", "USER_NOT_FOUND");
            }

            return new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role, user.IsActive);
        }
    }
}
