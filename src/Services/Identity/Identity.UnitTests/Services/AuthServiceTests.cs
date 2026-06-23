using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using Identity.Application.DTOs;
using Identity.Application.Services;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.Application.Interfaces;
using ShopEasy.Shared.Exceptions;

namespace Identity.UnitTests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IRefreshTokenRepository> _mockRefreshTokenRepository;
        private readonly Mock<IPasswordHasher> _mockPasswordHasher;
        private readonly Mock<IJwtTokenGenerator> _mockJwtTokenGenerator;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockRefreshTokenRepository = new Mock<IRefreshTokenRepository>();
            _mockPasswordHasher = new Mock<IPasswordHasher>();
            _mockJwtTokenGenerator = new Mock<IJwtTokenGenerator>();

            _authService = new AuthService(
                _mockUserRepository.Object,
                _mockRefreshTokenRepository.Object,
                _mockPasswordHasher.Object,
                _mockJwtTokenGenerator.Object);
        }

        [Fact]
        public async Task RegisterAsync_ShouldRegisterUser_WhenRequestIsValid()
        {
            // Arrange
            var request = new RegisterRequest("test@test.com", "Password123!", "John", "Doe");
            _mockUserRepository.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
                .ReturnsAsync((User)null);
            _mockPasswordHasher.Setup(h => h.HashPassword(request.Password))
                .Returns("hashed_password");
            _mockJwtTokenGenerator.Setup(g => g.GenerateAccessToken(It.IsAny<User>()))
                .Returns("access_token");
            _mockJwtTokenGenerator.Setup(g => g.GenerateRefreshToken())
                .Returns("refresh_token");

            // Act
            var result = await _authService.RegisterAsync(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("access_token", result.AccessToken);
            Assert.Equal("refresh_token", result.RefreshToken);
            Assert.Equal(request.Email, result.User.Email);

            _mockUserRepository.Verify(r => r.AddAsync(It.Is<User>(u => u.Email == request.Email), It.IsAny<CancellationToken>()), Times.Once);
            _mockRefreshTokenRepository.Verify(r => r.AddAsync(It.Is<RefreshToken>(t => t.Token == "refresh_token"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_ShouldThrowConflictException_WhenUserAlreadyExists()
        {
            // Arrange
            var request = new RegisterRequest("test@test.com", "Password123!", "John", "Doe");
            var existingUser = new User { Email = request.Email };
            _mockUserRepository.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingUser);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<AppException>(() => _authService.RegisterAsync(request, CancellationToken.None));
            Assert.Equal(ErrorType.Conflict, exception.ErrorType);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnTokens_WhenCredentialsAreValid()
        {
            // Arrange
            var request = new LoginRequest("test@test.com", "Password123!");
            var user = new User { Id = Guid.NewGuid(), Email = request.Email, PasswordHash = "hashed_password", IsActive = true };
            _mockUserRepository.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);
            _mockPasswordHasher.Setup(h => h.VerifyPassword(request.Password, user.PasswordHash))
                .Returns(true);
            _mockJwtTokenGenerator.Setup(g => g.GenerateAccessToken(user))
                .Returns("access_token");
            _mockJwtTokenGenerator.Setup(g => g.GenerateRefreshToken())
                .Returns("refresh_token");

            // Act
            var result = await _authService.LoginAsync(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("access_token", result.AccessToken);
            Assert.Equal("refresh_token", result.RefreshToken);
        }

        [Fact]
        public async Task LoginAsync_ShouldThrowBadRequestException_WhenCredentialsAreInvalid()
        {
            // Arrange
            var request = new LoginRequest("test@test.com", "WrongPassword");
            var user = new User { Email = request.Email, PasswordHash = "hashed_password", IsActive = true };
            _mockUserRepository.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);
            _mockPasswordHasher.Setup(h => h.VerifyPassword(request.Password, user.PasswordHash))
                .Returns(false);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<AppException>(() => _authService.LoginAsync(request, CancellationToken.None));
            Assert.Equal(ErrorType.BadRequest, exception.ErrorType);
        }
    }
}
