using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public interface IGalleryRepository
    {
        Task<IEnumerable<Gallery>> GetAllAsync();

        Task<IEnumerable<Gallery>> GetActiveAsync();

        Task<Gallery?> GetByIdAsync(int id);

        Task<Gallery> AddAsync(Gallery gallery);

        Task UpdateAsync(Gallery gallery);

        Task DeleteAsync(Gallery gallery);
    }
}
