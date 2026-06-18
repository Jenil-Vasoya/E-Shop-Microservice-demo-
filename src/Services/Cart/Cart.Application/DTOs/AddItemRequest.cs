using System;
using System.ComponentModel.DataAnnotations;

namespace Cart.Application.DTOs
{
    /// <summary>
    /// Request model for adding an item to the shopping cart.
    /// </summary>
    public class AddItemRequest
    {
        [Required(ErrorMessage = "Product ID is required.")]
        public Guid ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        public AddItemRequest() { }

        public AddItemRequest(Guid productId, int quantity)
        {
            ProductId = productId;
            Quantity = quantity;
        }
    }
}
