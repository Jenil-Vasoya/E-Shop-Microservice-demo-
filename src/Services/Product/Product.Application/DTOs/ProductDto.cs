using System;

namespace Product.Application.DTOs
{
    /// <summary>
    /// Data Transfer Object representing product details.
    /// </summary>
    public class ProductDto
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public string Sku { get; set; } = default!;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ProductDto() { }

        public ProductDto(Guid id, Guid categoryId, string name, string? description, string sku, decimal price, int stockQuantity, string? imageUrl, bool isActive, DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            CategoryId = categoryId;
            Name = name;
            Description = description;
            Sku = sku;
            Price = price;
            StockQuantity = stockQuantity;
            ImageUrl = imageUrl;
            IsActive = isActive;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
