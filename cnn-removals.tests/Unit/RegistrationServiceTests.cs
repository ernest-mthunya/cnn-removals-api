using cnn_removals.application.Interface;
using cnn_removals.application.Models;
using cnn_removals.application.Services;
using cnn_removals.domain.Entities;
using Moq;
using Xunit;

namespace cnn_removals.tests.Unit
{
    public class RegistrationServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IPasswordHasher> _mockPasswordHasher;
        private readonly RegistrationService _registrationService;

        public RegistrationServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockPasswordHasher = new Mock<IPasswordHasher>();
            _registrationService = new RegistrationService(_mockUnitOfWork.Object, _mockPasswordHasher.Object);
        }

        [Fact]
        public async Task RegisterAsync_WithValidRequest_CreatesNewUser()
        {
            // Arrange
            var userRequest = new UserRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Username = "johndoe",
                Password = "SecurePassword123!",
                MobileNumber = "0712345678",
                Province = "Western Cape",
                City = "Cape Town"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity>());
            _mockPasswordHasher.Setup(p => p.Hash(It.IsAny<string>())).Returns("hashedPassword");

            // Act
            var result = await _registrationService.RegisterAsync(userRequest);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John", result.FirstName);
            Assert.Equal("johndoe", result.Username);
            Assert.Equal("hashedPassword", result.Password);

            mockRepository.Verify(r => r.AddAsync(It.IsAny<UserEntity>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_WithDuplicateUsername_ThrowsException()
        {
            // Arrange
            var userRequest = new UserRequest
            {
                FirstName = "Jane",
                LastName = "Doe",
                Username = "johndoe",
                Password = "SecurePassword123!",
                MobileNumber = "0712345678"
            };

            var existingUser = new UserEntity
            {
                Id = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Doe",
                Username = "johndoe",
                Password = "hashedPassword",
                MobileNumber = "0712345678"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity> { existingUser });

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _registrationService.RegisterAsync(userRequest)
            );

            mockRepository.Verify(r => r.AddAsync(It.IsAny<UserEntity>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_WithNullProvince_UsesDefaultValue()
        {
            // Arrange
            var userRequest = new UserRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Username = "johndoe",
                Password = "SecurePassword123!",
                MobileNumber = "0712345678",
                Province = null,
                City = null
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity>());
            _mockPasswordHasher.Setup(p => p.Hash(It.IsAny<string>())).Returns("hashedPassword");

            // Act
            var result = await _registrationService.RegisterAsync(userRequest);

            // Assert
            Assert.Equal("Western Cape", result.Province);
            Assert.Equal("Cape Town", result.City);
        }

        [Fact]
        public async Task RegisterAsync_PasswordIsHashed_NotStoredAsPlaintext()
        {
            // Arrange
            var plainPassword = "SecurePassword123!";
            var hashedPassword = "bcrypt_hashed_value";

            var userRequest = new UserRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Username = "johndoe",
                Password = plainPassword,
                MobileNumber = "0712345678"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity>());
            _mockPasswordHasher.Setup(p => p.Hash(plainPassword)).Returns(hashedPassword);

            // Act
            var result = await _registrationService.RegisterAsync(userRequest);

            // Assert
            Assert.Equal(hashedPassword, result.Password);
            Assert.NotEqual(plainPassword, result.Password);
            _mockPasswordHasher.Verify(p => p.Hash(plainPassword), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_SetsCreatedAtToUtcNow()
        {
            // Arrange
            var userRequest = new UserRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Username = "johndoe",
                Password = "SecurePassword123!",
                MobileNumber = "0712345678"
            };

            var mockRepository = new Mock<IRepository<UserEntity>>();
            _mockUnitOfWork.Setup(u => u.Users).Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.Users.GetAllAsync()).ReturnsAsync(new List<UserEntity>());
            _mockPasswordHasher.Setup(p => p.Hash(It.IsAny<string>())).Returns("hashedPassword");

            var beforeTime = DateTime.UtcNow;

            // Act
            var result = await _registrationService.RegisterAsync(userRequest);

            var afterTime = DateTime.UtcNow;

            // Assert
            Assert.True(result.CreatedAt >= beforeTime && result.CreatedAt <= afterTime);
        }
    }
}
