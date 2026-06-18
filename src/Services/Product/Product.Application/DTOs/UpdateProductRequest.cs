using System;
using System.ComponentModel.DataAnnotations;

namespace Product.Application.DTOs
{
    /// <summary>
    /// Request DTO for updating a product.
    /// </summary>
    public class UpdateProductRequest
    {
        [Required(ErrorMessage = "Product ID is required.")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Category ID is required.")]
        public Guid CategoryId { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(500, ErrorMessage = "Product name cannot exceed 500 characters.")]
        public string Name { get; set; } = default!;

        public string? Description { get; set; }

        [Required(ErrorMessage = "SKU is required.")]
        [StringLength(100, ErrorMessage = "SKU cannot exceed 100 characters.")]
        public string Sku { get; set; } = default!;

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
        public int StockQuantity { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; }
    }
}
