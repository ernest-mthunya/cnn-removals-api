using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Models
{
    public class LoginRequest
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class LoginResponse
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = null!;
        public string Token { get; set; } = null!;
    }
}
