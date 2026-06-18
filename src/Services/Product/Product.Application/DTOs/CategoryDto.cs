using System;

namespace Product.Application.DTOs
{
    /// <summary>
    /// Data Transfer Object representing category details.
    /// </summary>
    public class CategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }

        public CategoryDto() { }

        public CategoryDto(Guid id, string name, string? description, DateTime createdAt)
        {
            Id = id;
            Name = name;
            Description = description;
            CreatedAt = createdAt;
        }
    }
}
