using System;
using System.Threading;
using System.Threading.Tasks;
using Cart.Application.DTOs;

namespace Cart.Application.Interfaces
{
    /// <summary>
    /// Client contract to validate product details with the Product Service.
    /// </summary>
    public interface IProductClient
    {
        /// <summary>
        /// Retrieves product details by identifier from the Product Service.
        /// </summary>
        Task<ProductValidationDto?> GetProductByIdAsync(Guid productId, CancellationToken cancellationToken);
    }
}
