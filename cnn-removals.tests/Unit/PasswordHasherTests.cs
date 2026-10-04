using cnn_removals.application.Services;
using Xunit;

namespace cnn_removals.tests.Unit
{
    public class PasswordHasherTests
    {
        private readonly PasswordHasher _passwordHasher;

        public PasswordHasherTests()
        {
            _passwordHasher = new PasswordHasher();
        }

        [Fact]
        public void Hash_WithValidPassword_ReturnsHashedPassword()
        {
            // Arrange
            var password = "SecurePassword123!";

            // Act
            var hashedPassword = _passwordHasher.Hash(password);

            // Assert
            Assert.NotNull(hashedPassword);
            Assert.NotEqual(password, hashedPassword);
            Assert.True(hashedPassword.Length > 0);
        }

        [Fact]
        public void Hash_WithSamePassword_ReturnsDifferentHashes()
        {
            // Arrange
            var password = "SecurePassword123!";

            // Act
            var hash1 = _passwordHasher.Hash(password);
            var hash2 = _passwordHasher.Hash(password);

            // Assert - BCrypt should generate different hashes each time
            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void Verify_WithCorrectPassword_ReturnsTrue()
        {
            // Arrange
            var password = "SecurePassword123!";
            var hashedPassword = _passwordHasher.Hash(password);

            // Act
            var result = _passwordHasher.Verify(password, hashedPassword);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void Verify_WithIncorrectPassword_ReturnsFalse()
        {
            // Arrange
            var password = "SecurePassword123!";
            var wrongPassword = "WrongPassword123!";
            var hashedPassword = _passwordHasher.Hash(password);

            // Act
            var result = _passwordHasher.Verify(wrongPassword, hashedPassword);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Verify_WithEmptyPassword_ReturnsFalse()
        {
            // Arrange
            var password = "SecurePassword123!";
            var emptyPassword = "";
            var hashedPassword = _passwordHasher.Hash(password);

            // Act
            var result = _passwordHasher.Verify(emptyPassword, hashedPassword);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData("password")]
        [InlineData("123456")]
        [InlineData("Test@1234")]
        public void Hash_WithVariousPasswords_AlwaysHashesSuccessfully(string password)
        {
            // Act
            var hashedPassword = _passwordHasher.Hash(password);

            // Assert
            Assert.NotNull(hashedPassword);
            Assert.NotEqual(password, hashedPassword);
            Assert.True(_passwordHasher.Verify(password, hashedPassword));
        }
    }
}
