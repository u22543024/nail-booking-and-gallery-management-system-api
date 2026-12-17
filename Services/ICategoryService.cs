using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();

        Task<IEnumerable<Category>> GetActiveCategoriesAsync();

        Task<Category?> GetCategoryByIdAsync(int categoryId);

        Task<Category> AddCategoryAsync(Category category);

        Task<bool> UpdateCategoryAsync(int categoryId, Category category);

        Task<bool> DeactivateCategoryAsync(int categoryId);
    }
}
