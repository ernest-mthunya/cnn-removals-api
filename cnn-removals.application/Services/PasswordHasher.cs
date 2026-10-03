using BCrypt.Net;
using cnn_removals.application.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Services
{
    /// <summary>
    /// BCrypt-based password hashing implementation
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        private const int WorkFactor = 12;

        /// <summary>
        /// Hashes a plaintext password using BCrypt with a work factor of 12
        /// </summary>
        /// <param name="password">The plaintext password to hash</param>
        /// <returns>The hashed password</returns>
        public string Hash(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password cannot be null or empty", nameof(password));
            }

            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: WorkFactor);
        }

        /// <summary>
        /// Verifies a plaintext password against a BCrypt hash
        /// </summary>
        /// <param name="password">The plaintext password to verify</param>
        /// <param name="hash">The BCrypt hash to verify against</param>
        /// <returns>True if the password matches the hash, false otherwise</returns>
        public bool Verify(string password, string hash)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(hash))
            {
                return false;
            }

            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hash);
            }
            catch
            {
                return false;
            }
        }
    }
}
