using System;

namespace Identity.Domain.Events
{
    /// <summary>
    /// Domain event raised when a new user registers in the system.
    /// </summary>
    public class UserRegisteredEvent
    {
        /// <summary>
        /// Gets the unique identifier of the registered user.
        /// </summary>
        public Guid UserId { get; }

        /// <summary>
        /// Gets the email address of the registered user.
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRegisteredEvent"/> class.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="email">The user email.</param>
        public UserRegisteredEvent(Guid userId, string email)
        {
            UserId = userId;
            Email = email;
        }
    }
}
