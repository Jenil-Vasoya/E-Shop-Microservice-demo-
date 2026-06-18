using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Product.Domain.Entities;

namespace Product.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for Category persistence operations.
    /// </summary>
    public interface ICategoryRepository
    {
        /// <summary>
        /// Retrieves a category by its identifier.
        /// </summary>
        Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a category by its name.
        /// </summary>
        Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves all categories.
        /// </summary>
        Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Adds a new category.
        /// </summary>
        Task AddAsync(Category category, CancellationToken cancellationToken);

        /// <summary>
        /// Updates an existing category.
        /// </summary>
        Task UpdateAsync(Category category, CancellationToken cancellationToken);
    }
}
