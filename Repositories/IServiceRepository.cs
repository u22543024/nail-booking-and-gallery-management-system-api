using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public interface IServiceRepository
    {
        Task<IEnumerable<Service>> GetAllAsync();

        Task<IEnumerable<Service>> GetActiveServicesAsync();

        Task<Service?> GetByIdAsync(int serviceId);

        Task<Service> AddAsync(Service service);

        Task UpdateAsync(Service service);

        Task DeleteAsync(Service service);
    }
}
