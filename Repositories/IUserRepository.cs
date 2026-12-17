using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetByEmailAsync(string email);

        Task<Role?> GetRoleByNameAsync(string roleName);

        Task CreateUserAsync(User user);
        Task<User?> GetByIdAsync(int userID);
        Task<bool> EmailExistsAsync(string email, int userID);
        Task UpdateUserAsync(User user);
    }
}
