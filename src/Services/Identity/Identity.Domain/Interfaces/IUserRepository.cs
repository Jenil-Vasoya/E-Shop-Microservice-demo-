using System;
using System.Threading;
using System.Threading.Tasks;
using Identity.Domain.Entities;

namespace Identity.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for User persistence operations.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Retrieves a user by their unique identifier.
        /// </summary>
        Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a user by their email address.
        /// </summary>
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

        /// <summary>
        /// Adds a new user to the repository.
        /// </summary>
        Task AddAsync(User user, CancellationToken cancellationToken);

        /// <summary>
        /// Updates an existing user in the repository.
        /// </summary>
        Task UpdateAsync(User user, CancellationToken cancellationToken);
    }
}
