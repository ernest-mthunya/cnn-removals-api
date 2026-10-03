using cnn_removals.application.Models;
using cnn_removals.domain.Entities;

namespace cnn_removals.application.Interface
{
    public interface IRegistrationService
    {
        Task<UserEntity> RegisterAsync(UserRequest request);
    }
}
