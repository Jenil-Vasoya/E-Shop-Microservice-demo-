using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using Product.Application.DTOs;
using Product.Application.Interfaces;
using NexusBridge.Shared.Exceptions;

namespace Product.Application.Services
{
    /// <summary>
    /// Implementation of the <see cref="ICategoryService"/> interface.
    /// Executes category data logic directly without MediatR.
    /// </summary>
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryService"/> class.
        /// </summary>
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        }

        /// <inheritdoc />
        public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllAsync(cancellationToken);
            return categories.Select(c => new CategoryDto(c.Id, c.Name, c.Description, c.CreatedAt));
        }

        /// <inheritdoc />
        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            var existing = await _categoryRepository.GetByNameAsync(request.Name, cancellationToken);
            if (existing != null)
            {
                throw new AppException(ErrorType.Conflict, $"Category with name '{request.Name}' already exists.", "CATEGORY_ALREADY_EXISTS");
            }

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _categoryRepository.AddAsync(category, cancellationToken);

            return new CategoryDto(category.Id, category.Name, category.Description, category.CreatedAt);
        }

        /// <inheritdoc />
        public async Task<CategoryDto> GetCategoryByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);
            if (category == null)
            {
                throw new AppException(ErrorType.NotFound, $"Category with ID {id} not found.", "CATEGORY_NOT_FOUND");
            }
            return new CategoryDto(category.Id, category.Name, category.Description, category.CreatedAt);
        }
    }
}
