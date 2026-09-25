using CnnRemovals.Application.Services;

namespace CnnRemoves.Tests
{
    public class PasswordHasherTests
    {
        private readonly PasswordHasher _sut; // System Under Test

        public PasswordHasherTests()
        {
            _sut = new PasswordHasher();
        }

        #region Hash Tests

        [Fact]
        public void Hash_ValidPassword_ReturnsHashedString()
        {
            // Arrange
            var password = "SecurePassword123!";

            // Act
            var hash = _sut.Hash(password);

            // Assert
            Assert.NotNull(hash);
            Assert.NotEmpty(hash);
            Assert.NotEqual(password, hash);
            Assert.StartsWith("$2", hash); // BCrypt hashes start with $2a$, $2b$, or $2y$
        }

        [Fact]
        public void Hash_SamePasswordCalledTwice_ReturnsDifferentHashesDueToSalting()
        {
            // Arrange
            var password = "SecurePassword123!";

            // Act
            var hash1 = _sut.Hash(password);
            var hash2 = _sut.Hash(password);

            // Assert
            Assert.NotEqual(hash1, hash2);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Hash_NullOrWhitespacePassword_ThrowsArgumentException(string? invalidPassword)
        {
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => _sut.Hash(invalidPassword!));
            Assert.Equal("password", exception.ParamName);
        }

        #endregion

        #region Verify Tests

        [Fact]
        public void Verify_CorrectPasswordAndHash_ReturnsTrue()
        {
            // Arrange
            var password = "MySecretPassword1!";
            var hash = _sut.Hash(password);

            // Act
            var result = _sut.Verify(password, hash);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void Verify_IncorrectPassword_ReturnsFalse()
        {
            // Arrange
            var password = "MySecretPassword1!";
            var wrongPassword = "WrongPassword123!";
            var hash = _sut.Hash(password);

            // Act
            var result = _sut.Verify(wrongPassword, hash);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Verify_NullOrWhitespacePassword_ReturnsFalse(string? invalidPassword)
        {
            // Arrange
            var validHash = _sut.Hash("ValidPassword123!");

            // Act
            var result = _sut.Verify(invalidPassword!, validHash);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Verify_NullOrWhitespaceHash_ReturnsFalse(string? invalidHash)
        {
            // Act
            var result = _sut.Verify("ValidPassword123!", invalidHash!);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Verify_InvalidHashFormat_ReturnsFalse()
        {
            // Arrange
            var password = "ValidPassword123!";
            var malformedHash = "not_a_valid_bcrypt_hash";

            // Act
            var result = _sut.Verify(password, malformedHash);

            // Assert
            Assert.False(result);
        }

        #endregion
    }
}
