using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Product.Application.DTOs;

namespace Product.Application.Interfaces
{
    /// <summary>
    /// Service interface for managing category data.
    /// </summary>
    public interface ICategoryService
    {
        /// <summary>
        /// Retrieves all categories.
        /// </summary>
        Task<IEnumerable<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Creates a new category.
        /// </summary>
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a category by its identifier.
        /// </summary>
        Task<CategoryDto> GetCategoryByIdAsync(System.Guid id, CancellationToken cancellationToken);
    }
}
