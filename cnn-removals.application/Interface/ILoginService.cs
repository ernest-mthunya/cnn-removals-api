using cnn_removals.application.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace cnn_removals.application.Interface
{
    public interface ILoginService
    {
        /// <summary>
        /// Authenticates a user and returns a JWT token
        /// </summary>
        /// <param name="request">The login credentials</param>
        /// <returns>LoginResponse with JWT token if authenticated, throws exception if invalid</returns>
        Task<LoginResponse> LoginAsync(LoginRequest request);
    }
}
