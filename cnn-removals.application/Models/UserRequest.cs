using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Models
{
    public class UserRequest
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string MobileNumber { get; set; } = null!;
        public string? Province { get; set; }
        public string? City { get; set; }
    }
}
