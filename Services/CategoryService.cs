using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Repositories;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _categoryRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
        {
            return await _categoryRepository.GetActiveAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int categoryId)
        {
            return await _categoryRepository.GetByIdAsync(categoryId);
        }

        public async Task<Category> AddCategoryAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
                throw new ArgumentException("Category name is required.");

            category.CategoryName = category.CategoryName.Trim();

            if (await _categoryRepository.ExistsByNameAsync(category.CategoryName))
                throw new ArgumentException("A category with this name already exists.");

            category.IsActive = true;

            return await _categoryRepository.AddAsync(category);
        }

        public async Task<bool> UpdateCategoryAsync(int categoryId,Category category)
        {
            var existingCategory = await _categoryRepository.GetByIdAsync(categoryId);

            if (existingCategory == null)
                return false;

            if (string.IsNullOrWhiteSpace(category.CategoryName))
                throw new ArgumentException("Category name is required.");

            string categoryName = category.CategoryName.Trim();

            if (await _categoryRepository.ExistsByNameAsync(
                categoryName, categoryId))
            {
                throw new ArgumentException(
                    "Another category with this name already exists.");
            }

            existingCategory.CategoryName = categoryName;
            existingCategory.Description = category.Description?.Trim();

            await _categoryRepository.UpdateAsync(existingCategory);

            return true;
        }

        public async Task<bool> DeactivateCategoryAsync(int categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);

            if (category == null)
                return false;

            if (await _categoryRepository.HasActiveServicesAsync(categoryId))
            {
                throw new InvalidOperationException(
                    "This category cannot be deactivated because it has active services assigned to it.");
            }

            category.IsActive = false;

            await _categoryRepository.UpdateAsync(category);

            return true;
        }
    }
}

