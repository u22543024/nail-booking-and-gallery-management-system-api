using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Repositories;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _serviceRepository;

        public ServiceService(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async Task<IEnumerable<ServiceResponseDTO>> GetAllServicesAsync()
        {
            
            var services = await _serviceRepository.GetAllAsync();

            return services.Select(service => new ServiceResponseDTO
            {
                ServiceID = service.ServiceID,
                ServiceName = service.ServiceName,
                Description = service.Description,
                Price = service.Price,
                DurationMinutes = service.DurationMinutes,
                CategoryID = service.CategoryID,
                CategoryName = service.Category?.CategoryName ?? string.Empty,
                IsActive = service.IsActive
            });
        }

        public async Task<IEnumerable<ServiceResponseDTO>> GetActiveServicesAsync()
        {
            var services = await _serviceRepository.GetActiveServicesAsync();

            return services.Select(service => new ServiceResponseDTO
            {
                ServiceID = service.ServiceID,
                ServiceName = service.ServiceName,
                Description = service.Description,
                Price = service.Price,
                DurationMinutes = service.DurationMinutes,
                CategoryID = service.CategoryID,
                CategoryName = service.Category?.CategoryName ?? string.Empty,
                IsActive = service.IsActive
            });
        }

        public async Task<ServiceResponseDTO?> GetServiceByIdAsync(int serviceId)
        {
            var service = await _serviceRepository.GetByIdAsync(serviceId);

            if (service == null)
                return null;

            return new ServiceResponseDTO
            {
                ServiceID = service.ServiceID,
                ServiceName = service.ServiceName,
                Description = service.Description,
                Price = service.Price,
                DurationMinutes = service.DurationMinutes,
                CategoryID = service.CategoryID,
                CategoryName = service.Category?.CategoryName ?? string.Empty,
                IsActive = service.IsActive
            };
        }

        public async Task<ServiceResponseDTO> AddServiceAsync(Service service)
        {
            if (string.IsNullOrWhiteSpace(service.ServiceName))
                throw new ArgumentException("Service name is required.");

            if (service.Price < 0)
                throw new ArgumentException("Service price cannot be negative.");

            if (service.DurationMinutes <= 0)
                throw new ArgumentException("Service duration must be greater than zero.");

            if (service.CategoryID <= 0)
                throw new ArgumentException("Please select a valid service category.");

            service.ServiceName = service.ServiceName.Trim();
            service.IsActive = true;

            var createdService = await _serviceRepository.AddAsync(service);
            return new ServiceResponseDTO
            {
                ServiceID = createdService.ServiceID,
                ServiceName = createdService.ServiceName,
                Description = createdService.Description,
                Price = createdService.Price,
                DurationMinutes = createdService.DurationMinutes,
                CategoryID = createdService.CategoryID,
                CategoryName = createdService.Category?.CategoryName ?? string.Empty,
                IsActive = createdService.IsActive
            };
        }

        public async Task<ServiceResponseDTO?> UpdateServiceAsync(int serviceId, Service service)
        {
            var existingService = await _serviceRepository.GetByIdAsync(serviceId);

            if (existingService == null)
                return null;

            if (string.IsNullOrWhiteSpace(service.ServiceName))
                throw new ArgumentException("Service name is required.");

            if (service.Price < 0 || service.DurationMinutes <= 0)
                throw new ArgumentException("Invalid price or service duration.");

            if (service.CategoryID <= 0)
                throw new ArgumentException("Please select a valid service category.");

            existingService.ServiceName = service.ServiceName.Trim();
            existingService.Description = service.Description;
            existingService.Price = service.Price;
            existingService.DurationMinutes = service.DurationMinutes;
            existingService.CategoryID = service.CategoryID;

            await _serviceRepository.UpdateAsync(existingService);

            // Reload service to get the updated category
            var updatedService = await _serviceRepository.GetByIdAsync(serviceId);

            if (updatedService == null)
                return null;

            return new ServiceResponseDTO
            {
                ServiceID = updatedService.ServiceID,
                ServiceName = updatedService.ServiceName,
                Description = updatedService.Description,
                Price = updatedService.Price,
                DurationMinutes = updatedService.DurationMinutes,
                CategoryID = updatedService.CategoryID,
                CategoryName = updatedService.Category?.CategoryName ?? string.Empty,
                IsActive = updatedService.IsActive
            };
        }

        public async Task<bool> DeactivateServiceAsync(int serviceId)
        {
            var service = await _serviceRepository.GetByIdAsync(serviceId);

            if (service == null)
                return false;

            service.IsActive = false;

            await _serviceRepository.UpdateAsync(service);

            return true;
        }
    }
}
