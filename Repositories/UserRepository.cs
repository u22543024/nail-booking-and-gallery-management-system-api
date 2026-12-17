using Microsoft.EntityFrameworkCore;
using NailBookingAndGalleryManagementSystemAPI.Data;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly NailDbContext _context;

        public UserRepository(NailDbContext context)
        {
            _context = context;
        }
        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.User
                .AsNoTracking()
                .Include(u => u.Role)
                .OrderByDescending(u => u.CreatedDate)
                .ToListAsync();
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.User
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            return await _context.Role
                .FirstOrDefaultAsync(x => x.RoleName == roleName);
        }

        public async Task CreateUserAsync(User user)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Create the user account.
                await _context.User.AddAsync(user);
                await _context.SaveChangesAsync();

                // Find an existing guest customer.
                var customer = await _context.Customer
                    .FirstOrDefaultAsync(c => c.Email == user.Email);

                // Link the existing customer to the new user.
                if (customer != null)
                {
                    if (customer.UserID != null)
                    {
                        throw new InvalidOperationException("This customer is already linked to an account.");
                    }

                    customer.UserID = user.UserID;
                    customer.ModifiedDate = DateTime.UtcNow;
                    customer.ModifiedBy = "Registration";

                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<User?> GetByIdAsync(int userID)
        {
            return await _context.User
                .Include(u => u.Customer)
                .FirstOrDefaultAsync(u => u.UserID == userID);
        }

        public async Task<bool> EmailExistsAsync(string email, int userID)
        {
            return await _context.User
                .AnyAsync(u => u.Email == email && u.UserID != userID);
        }

        public async Task UpdateUserAsync(User user)
        {
            user.ModifiedDate = DateTime.UtcNow;

            // Update the linked guest/customer record as well.
            if (user.Customer != null)
            {
                user.Customer.FullName = user.FullName;
                user.Customer.Email = user.Email;
                user.Customer.Phone = user.Phone;
                user.Customer.ModifiedDate = DateTime.UtcNow;
                user.Customer.ModifiedBy = "Customer Profile";
            }

            await _context.SaveChangesAsync();
        }
    }
}
