using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using Product.Infrastructure.Data;

namespace Product.Infrastructure.Repositories
{
    /// <summary>
    /// Implements repository operations for Categories.
    /// </summary>
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ProductDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryRepository"/> class.
        /// </summary>
        public CategoryRepository(ProductDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a category by ID.
        /// </summary>
        public async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        /// <summary>
        /// Retrieves a category by Name.
        /// </summary>
        public async Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.Name == name, cancellationToken);
        }

        /// <summary>
        /// Retrieves all categories.
        /// </summary>
        public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Categories.ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Adds a new category.
        /// </summary>
        public async Task AddAsync(Category category, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(category);
            await _context.Categories.AddAsync(category, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Updates an existing category.
        /// </summary>
        public async Task UpdateAsync(Category category, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(category);
            _context.Categories.Update(category);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
