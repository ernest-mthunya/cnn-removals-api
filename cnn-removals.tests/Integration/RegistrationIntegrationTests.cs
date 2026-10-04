using cnn_removals.application.Interface;
using cnn_removals.application.Models;
using cnn_removals.application.Services;
using cnn_removals.infrastucture.Repository;
using Xunit;

namespace cnn_removals.tests.Integration
{
    public class RegistrationIntegrationTests : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;

        public RegistrationIntegrationTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
            _fixture.ResetDatabase();
        }

        [Fact]
        public async Task RegisterUser_WithValidData_SavesUserToDatabase()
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

            var passwordHasher = new PasswordHasher();
            var unitOfWork = new UnitOfWork(_fixture.Context);
            var registrationService = new RegistrationService(unitOfWork, passwordHasher);

            // Act
            var result = await registrationService.RegisterAsync(userRequest);
            var userFromDb = await _fixture.Context.Users.FindAsync(result.Id);

            // Assert
            Assert.NotNull(userFromDb);
            Assert.Equal("John", userFromDb.FirstName);
            Assert.Equal("johndoe", userFromDb.Username);
            Assert.NotEqual("SecurePassword123!", userFromDb.Password);
            Assert.True(passwordHasher.Verify("SecurePassword123!", userFromDb.Password));
        }

        [Fact]
        public async Task RegisterMultipleUsers_SavesAllUsersToDatabase()
        {
            // Arrange
            var users = new List<UserRequest>
            {
                new UserRequest
                {
                    FirstName = "John",
                    LastName = "Doe",
                    Username = "johndoe",
                    Password = "Password123!",
                    MobileNumber = "0712345678"
                },
                new UserRequest
                {
                    FirstName = "Jane",
                    LastName = "Smith",
                    Username = "janesmith",
                    Password = "Password456!",
                    MobileNumber = "0798765432"
                }
            };

            var passwordHasher = new PasswordHasher();
            var unitOfWork = new UnitOfWork(_fixture.Context);
            var registrationService = new RegistrationService(unitOfWork, passwordHasher);

            // Act
            foreach (var user in users)
            {
                await registrationService.RegisterAsync(user);
            }

            var dbUsers = _fixture.Context.Users.ToList();

            // Assert
            Assert.Equal(2, dbUsers.Count);
            Assert.Contains(dbUsers, u => u.Username == "johndoe");
            Assert.Contains(dbUsers, u => u.Username == "janesmith");
        }

        [Fact]
        public async Task RegisterUser_DuplicateUsername_PreventsDuplicateRegistration()
        {
            // Arrange
            var userRequest1 = new UserRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Username = "johndoe",
                Password = "Password123!",
                MobileNumber = "0712345678"
            };

            var userRequest2 = new UserRequest
            {
                FirstName = "Jane",
                LastName = "Doe",
                Username = "johndoe", // Same username
                Password = "Password456!",
                MobileNumber = "0712345679"
            };

            var passwordHasher = new PasswordHasher();
            var unitOfWork = new UnitOfWork(_fixture.Context);
            var registrationService = new RegistrationService(unitOfWork, passwordHasher);

            // Act & Assert
            await registrationService.RegisterAsync(userRequest1);

            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await registrationService.RegisterAsync(userRequest2)
            );

            var dbUsers = _fixture.Context.Users.ToList();
            Assert.Single(dbUsers);
        }

        [Fact]
        public async Task RegisterUser_PasswordIsHashed_NotPlaintext()
        {
            // Arrange
            var plainPassword = "SecurePassword123!";
            var userRequest = new UserRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Username = "johndoe",
                Password = plainPassword,
                MobileNumber = "0712345678"
            };

            var passwordHasher = new PasswordHasher();
            var unitOfWork = new UnitOfWork(_fixture.Context);
            var registrationService = new RegistrationService(unitOfWork, passwordHasher);

            // Act
            var result = await registrationService.RegisterAsync(userRequest);
            var userFromDb = await _fixture.Context.Users.FindAsync(result.Id);

            // Assert
            Assert.NotEqual(plainPassword, userFromDb.Password);
            Assert.True(passwordHasher.Verify(plainPassword, userFromDb.Password));
        }

        [Fact]
        public async Task LoginAfterRegistration_WithCorrectCredentials_Succeeds()
        {
            // Arrange
            var plainPassword = "SecurePassword123!";
            var userRequest = new UserRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Username = "johndoe",
                Password = plainPassword,
                MobileNumber = "0712345678"
            };

            var passwordHasher = new PasswordHasher();
            var unitOfWork = new UnitOfWork(_fixture.Context);
            var registrationService = new RegistrationService(unitOfWork, passwordHasher);

            // Register user
            await registrationService.RegisterAsync(userRequest);

            // Create new UnitOfWork for login (simulating fresh request)
            var loginUnitOfWork = new UnitOfWork(_fixture.Context);

            // Act
            var registeredUser = _fixture.Context.Users.FirstOrDefault(u => u.Username == "johndoe");

            // Assert
            Assert.NotNull(registeredUser);
            Assert.True(passwordHasher.Verify(plainPassword, registeredUser.Password));
        }
    }
}
