using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Interface
{
    public interface IPasswordHasher
    {
        /// <summary>
        /// Interface for password hashing and verification operations
        /// </summary>
        public interface IPasswordHasher
        {
            /// <summary>
            /// Hashes a plaintext password securely using BCrypt
            /// </summary>
            /// <param name="password">The plaintext password to hash</param>
            /// <returns>The hashed password</returns>
            string Hash(string password);

            /// <summary>
            /// Verifies a plaintext password against a hashed password
            /// </summary>
            /// <param name="password">The plaintext password to verify</param>
            /// <param name="hash">The hashed password to verify against</param>
            /// <returns>True if the password matches the hash, false otherwise</returns>
            bool Verify(string password, string hash);
        }
    }
}
