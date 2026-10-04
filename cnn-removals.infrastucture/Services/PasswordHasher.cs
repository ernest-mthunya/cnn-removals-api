using cnn_removals.application.Interface;
using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.infrastucture.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool Verify(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
