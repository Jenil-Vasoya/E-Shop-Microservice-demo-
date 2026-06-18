using System;
using System.Collections.Generic;

namespace Cart.Domain.Entities
{
    /// <summary>
    /// Represents a shopping cart belonging to a user.
    /// </summary>
    public class Cart
    {
        /// <summary>
        /// Gets or sets the unique identifier of the cart.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the owner's user identifier.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the cart was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the timestamp when the cart was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the collection of cart items.
        /// </summary>
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
