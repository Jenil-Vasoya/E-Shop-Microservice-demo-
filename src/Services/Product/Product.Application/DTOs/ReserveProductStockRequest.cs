using System;
using System.ComponentModel.DataAnnotations;

namespace Product.Application.DTOs
{
    /// <summary>
    /// Request DTO for reserving product stock.
    /// </summary>
    public class ReserveProductStockRequest
    {
        [Required(ErrorMessage = "Product ID is required.")]
        public Guid ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Reservation quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}
