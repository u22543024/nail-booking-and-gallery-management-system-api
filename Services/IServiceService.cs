using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface IServiceService
    {
        Task<IEnumerable<ServiceResponseDTO>> GetAllServicesAsync();

        Task<IEnumerable<ServiceResponseDTO>> GetActiveServicesAsync();

        Task<ServiceResponseDTO?> GetServiceByIdAsync(int serviceId);

        Task<ServiceResponseDTO> AddServiceAsync(Service service);

        Task<ServiceResponseDTO?> UpdateServiceAsync(int serviceId, Service service);

        Task<bool> DeactivateServiceAsync(int serviceId);
    }
}
