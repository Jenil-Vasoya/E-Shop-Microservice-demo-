using System;

namespace Cart.Application.DTOs
{
    /// <summary>
    /// Represents the product state returned from the Product Service.
    /// </summary>
    public class ProductValidationDto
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

        public ProductValidationDto() { }

        public ProductValidationDto(Guid id, Guid categoryId, string name, string? description, string sku, decimal price, int stockQuantity, string? imageUrl, bool isActive)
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
        }
    }
}
