using NailBookingAndGalleryManagementSystemAPI.DTO;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface IUserService
    {
        Task<List<UserDTO>> GetAllUsersAsync();
        Task<CustomerProfileDTO> GetCustomerProfileAsync(int userID);
        Task UpdateCustomerProfileAsync(int userID, UpdateCustomerProfileDTO request);
    }
}
