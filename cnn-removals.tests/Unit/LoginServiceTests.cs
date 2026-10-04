using cnn_removals.application.Interface;
using cnn_removals.application.Models;
using cnn_removals.application.Services;
using cnn_removals.domain.Entities;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace cnn_removals.tests.Unit
{
    public class LoginServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IPasswordHasher> _mockPasswordHasher;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly LoginService _loginService;

        public LoginServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockPasswordHasher = new Mock<IPasswordHasher>();
            _mockConfiguration = new Mock<IConfiguration>();

            SetupMockConfiguration();

            _loginService = new LoginService(_mockUnitOfWork.Object, _mockPasswordHasher.Object, _mockConfiguration.Object);
        }

        private void SetupMockConfiguration()
        {
            var jwtSettings = new Mock<IConfigurationSection>();
            jwtSettings.Setup(x => x["SecretKey"]).Returns("your-super-secret-key-change-this-in-production-at-least-32-characters-long");
            jwtSettings.Setup(x => x["Issuer"]).Returns("cnn-removals-api");
            jwtSettings.Setup(x => x["Audience"]).Returns("cnn-removals-client");
            jwtSettings.Setup(x => x["ExpirationHours"]).Returns("24");

            _mockConfiguration.Setup(x => x.GetSection("JwtSettings")).Returns(jwtSettings.Object);
        }

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ReturnsLoginResponse()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "johndoe",
                Password = "SecurePassword123!"
            };

            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "johndoe",
                Password = "hashedPassword",
                FirstName = "John",
                LastName = "Doe",
                MobileNumber = "0712345678"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity> { user });
            _mockPasswordHasher.Setup(p => p.Verify(loginRequest.Password, user.Password)).Returns(true);

            // Act
            var result = await _loginService.LoginAsync(loginRequest);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.UserId);
            Assert.Equal(user.Username, result.Username);
            Assert.NotNull(result.Token);
            Assert.NotEmpty(result.Token);
        }

        [Fact]
        public async Task LoginAsync_WithInvalidUsername_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "nonexistent",
                Password = "SecurePassword123!"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity>());

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _loginService.LoginAsync(loginRequest)
            );
        }

        [Fact]
        public async Task LoginAsync_WithWrongPassword_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "johndoe",
                Password = "WrongPassword123!"
            };

            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "johndoe",
                Password = "hashedPassword",
                FirstName = "John",
                LastName = "Doe",
                MobileNumber = "0712345678"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity> { user });
            _mockPasswordHasher.Setup(p => p.Verify(loginRequest.Password, user.Password)).Returns(false);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _loginService.LoginAsync(loginRequest)
            );
        }

        [Fact]
        public async Task LoginAsync_GeneratesValidJwtToken()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "johndoe",
                Password = "SecurePassword123!"
            };

            var userId = Guid.NewGuid();
            var user = new UserEntity
            {
                Id = userId,
                Username = "johndoe",
                Password = "hashedPassword",
                FirstName = "John",
                LastName = "Doe",
                MobileNumber = "0712345678"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity> { user });
            _mockPasswordHasher.Setup(p => p.Verify(loginRequest.Password, user.Password)).Returns(true);

            // Act
            var result = await _loginService.LoginAsync(loginRequest);

            // Assert
            Assert.NotNull(result.Token);
            Assert.Contains("eyJ", result.Token); // JWT tokens start with 'eyJ' (base64 encoded header)
        }

        [Fact]
        public async Task LoginAsync_VerifiesPasswordUsingPasswordHasher()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "johndoe",
                Password = "SecurePassword123!"
            };

            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "johndoe",
                Password = "hashedPassword",
                FirstName = "John",
                LastName = "Doe"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity> { user });
            _mockPasswordHasher.Setup(p => p.Verify(loginRequest.Password, user.Password)).Returns(true);

            // Act
            await _loginService.LoginAsync(loginRequest);

            // Assert
            _mockPasswordHasher.Verify(p => p.Verify(loginRequest.Password, user.Password), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_ReturnsCorrectUserInfo()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Username = "testuser",
                Password = "password123"
            };

            var userId = Guid.NewGuid();
            var user = new UserEntity
            {
                Id = userId,
                Username = "testuser",
                Password = "hashed"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity> { user });
            _mockPasswordHasher.Setup(p => p.Verify(loginRequest.Password, user.Password)).Returns(true);

            // Act
            var result = await _loginService.LoginAsync(loginRequest);

            // Assert
            Assert.Equal(userId, result.UserId);
            Assert.Equal("testuser", result.Username);
        }
    }
}
