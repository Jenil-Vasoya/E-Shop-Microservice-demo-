namespace Identity.Application.Interfaces
{
    /// <summary>
    /// Service contract for hashing passwords and verifying them.
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Hashes a plain text password.
        /// </summary>
        string HashPassword(string password);

        /// <summary>
        /// Verifies a plain text password against a hash.
        /// </summary>
        bool VerifyPassword(string password, string hashedPassword);
    }
}
