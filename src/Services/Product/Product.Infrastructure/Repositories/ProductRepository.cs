using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using Product.Infrastructure.Data;

namespace Product.Infrastructure.Repositories
{
    /// <summary>
    /// Implements repository operations for Products.
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductRepository"/> class.
        /// </summary>
        public ProductRepository(ProductDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a product by its unique identifier.
        /// </summary>
        public async Task<Domain.Entities.Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        /// <summary>
        /// Retrieves a product by its SKU.
        /// </summary>
        public async Task<Domain.Entities.Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken)
        {
            return await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Sku == sku, cancellationToken);
        }

        /// <summary>
        /// Retrieves paginated, filtered, and searched products.
        /// </summary>
        public async Task<(IEnumerable<Domain.Entities.Product> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            Guid? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            string? search,
            CancellationToken cancellationToken)
        {
            var query = _context.Products.Include(p => p.Category).AsNoTracking().AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                // Full-text search using Npgsql tsvector support
                query = query.Where(p => EF.Functions.ToTsVector("english", p.Name).Matches(EF.Functions.PlainToTsQuery("english", search)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(p => p.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        /// <summary>
        /// Adds a new product.
        /// </summary>
        public async Task AddAsync(Domain.Entities.Product product, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(product);
            await _context.Products.AddAsync(product, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Updates an existing product.
        /// </summary>
        public async Task UpdateAsync(Domain.Entities.Product product, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(product);
            _context.Products.Update(product);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Deletes a product.
        /// </summary>
        public async Task DeleteAsync(Domain.Entities.Product product, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(product);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
