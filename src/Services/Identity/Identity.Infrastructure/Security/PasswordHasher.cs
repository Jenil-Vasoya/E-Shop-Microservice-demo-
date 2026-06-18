using BCrypt.Net;
using Identity.Application.Interfaces;

namespace Identity.Infrastructure.Security
{
    /// <summary>
    /// Implements password hashing and verification using BCrypt.
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        /// <summary>
        /// Hashes a plain-text password using BCrypt.
        /// </summary>
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, 12);
        }

        /// <summary>
        /// Verifies a password against a BCrypt hash.
        /// </summary>
        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
