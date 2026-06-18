using System;
using System.ComponentModel.DataAnnotations;

namespace Product.Application.DTOs
{
    /// <summary>
    /// Request DTO for updating a product's stock.
    /// </summary>
    public class UpdateProductStockRequest
    {
        [Required(ErrorMessage = "Product ID is required.")]
        public Guid ProductId { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
        public int NewQuantity { get; set; }
    }
}
