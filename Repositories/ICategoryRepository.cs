using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();

        Task<IEnumerable<Category>> GetActiveAsync();

        Task<Category?> GetByIdAsync(int categoryId);

        Task<Category> AddAsync(Category category);

        Task UpdateAsync(Category category);

        Task<bool> ExistsByNameAsync(string categoryName, int? excludeCategoryID = null);

        Task<bool> HasActiveServicesAsync(int categoryId);
    }
}
