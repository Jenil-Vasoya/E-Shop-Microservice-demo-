using System;

namespace Product.Domain.Events
{
    /// <summary>
    /// Event raised when the stock quantity of a product is updated.
    /// </summary>
    public class ProductStockUpdatedEvent
    {
        /// <summary>
        /// Gets the unique identifier of the product.
        /// </summary>
        public Guid ProductId { get; }

        /// <summary>
        /// Gets the SKU of the product.
        /// </summary>
        public string Sku { get; }

        /// <summary>
        /// Gets the new stock quantity.
        /// </summary>
        public int NewStockQuantity { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductStockUpdatedEvent"/> class.
        /// </summary>
        /// <param name="productId">Product identifier.</param>
        /// <param name="sku">Product SKU.</param>
        /// <param name="newStockQuantity">New stock quantity.</param>
        public ProductStockUpdatedEvent(Guid productId, string sku, int newStockQuantity)
        {
            ProductId = productId;
            Sku = sku;
            NewStockQuantity = newStockQuantity;
        }
    }
}
