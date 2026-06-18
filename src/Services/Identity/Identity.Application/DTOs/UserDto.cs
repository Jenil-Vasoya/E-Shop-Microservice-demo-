using System;

namespace Identity.Application.DTOs
{
    /// <summary>
    /// Data Transfer Object representing user profile details.
    /// </summary>
    public class UserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Role { get; set; } = default!;
        public bool IsActive { get; set; }

        public UserDto() { }

        public UserDto(Guid id, string email, string firstName, string lastName, string role, bool isActive)
        {
            Id = id;
            Email = email;
            FirstName = firstName;
            LastName = lastName;
            Role = role;
            IsActive = isActive;
        }
    }
}
