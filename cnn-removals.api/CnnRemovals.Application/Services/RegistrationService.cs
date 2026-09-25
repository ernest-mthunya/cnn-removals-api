using CnnRemovals.Domain.Entities;

namespace CnnRemovals.Application.Services;

public interface IRegistrationService
{
    Task<UserEntity> RegisterAsync(string firstName, string lastName, string username, string password, string mobileNumber, string? province = null, string? city = null);
}

public class RegistrationService : IRegistrationService
{
    private readonly List<UserEntity> _users = new();

    public Task<UserEntity> RegisterAsync(string firstName, string lastName, string username, string password, string mobileNumber, string? province = null, string? city = null)
    {
        var user = new UserEntity
        {
            FirstName = firstName,
            LastName = lastName,
            Username = username,
            Password = password,
            MobileNumber = mobileNumber,
            Province = province ?? "Western Cape",
            City = city ?? "Cape Town"
        };

        _users.Add(user);
        return Task.FromResult(user);
    }
}
