using System;
using System.ComponentModel.DataAnnotations;

namespace Cart.Application.DTOs
{
    /// <summary>
    /// Request model for updating cart item quantity.
    /// </summary>
    public class UpdateItemQuantityRequest
    {
        [Required(ErrorMessage = "Product ID is required.")]
        public Guid ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        public UpdateItemQuantityRequest() { }

        public UpdateItemQuantityRequest(Guid productId, int quantity)
        {
            ProductId = productId;
            Quantity = quantity;
        }
    }
}
