using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Repositories;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<UserDTO>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();

            return users.Select(user => new UserDTO
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                RoleName = user.Role?.RoleName ?? "Unknown",
                IsActive = user.IsActive,
                CreatedDate = user.CreatedDate
            }).ToList();
        }
    
        public async Task<CustomerProfileDTO> GetCustomerProfileAsync(int userID)
        {
            var user = await _userRepository.GetByIdAsync(userID);

            if (user == null)
                throw new KeyNotFoundException("Customer account not found.");

            return new CustomerProfileDTO
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone
            };
        }

        public async Task UpdateCustomerProfileAsync(
            int userID,
            UpdateCustomerProfileDTO request)
        {
            var user = await _userRepository.GetByIdAsync(userID);

            if (user == null)
                throw new KeyNotFoundException("Customer account not found.");

            string email = request.Email.Trim();

            // Check whether another user already uses this email.
            bool emailExists = await _userRepository.EmailExistsAsync(email, userID);

            if (emailExists)
                throw new InvalidOperationException(
                    "An account with this email address already exists.");

            user.FullName = request.FullName.Trim();
            user.Email = email;
            user.Phone = request.Phone.Trim();

            await _userRepository.UpdateUserAsync(user);
        }
    }
}

