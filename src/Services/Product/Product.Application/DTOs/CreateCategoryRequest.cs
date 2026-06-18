using System.ComponentModel.DataAnnotations;

namespace Product.Application.DTOs
{
    /// <summary>
    /// Request DTO for creating a category.
    /// </summary>
    public class CreateCategoryRequest
    {
        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(200, ErrorMessage = "Category name cannot exceed 200 characters.")]
        public string Name { get; set; } = default!;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }
    }
}
