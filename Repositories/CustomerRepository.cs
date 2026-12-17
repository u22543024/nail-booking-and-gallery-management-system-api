using Microsoft.EntityFrameworkCore;
using NailBookingAndGalleryManagementSystemAPI.Data;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public class CustomerRepository : ICustomerRepository   
    {
        private readonly NailDbContext _context;

        public CustomerRepository(NailDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customer.AsNoTracking().ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int customerId)
        {
            return await _context.Customer.FirstOrDefaultAsync(x => x.CustomerID == customerId);
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _context.Customer.FirstOrDefaultAsync(x => x.Email == email);
        }
        public async Task<Customer?> GetByUserIdAsync(int userID)
        {
            return await _context.Customer
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserID == userID);
        }
        public async Task<Customer> AddAsync(Customer customer)
        {
            await _context.Customer.AddAsync(customer);
            await _context.SaveChangesAsync();

            return customer;
        }

        public async Task UpdateAsync(Customer customer)
        {
            _context.Customer.Update(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Customer>> SearchAsync(string search)
        {
            return await _context.Customer
                .AsNoTracking()
                .Where(x =>
                    x.FullName.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.Phone.Contains(search))
                .OrderBy(x => x.FullName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsAsync(int customerId)
        {
            return await _context.Appointment
                .AsNoTracking()
                .Where(x => x.CustomerID == customerId)
                .Include(x => x.AppointmentServices)
                    .ThenInclude(x => x.Service)
                .OrderByDescending(x => x.AppointmentDate)
                .ThenByDescending(x => x.StartTime)
                .ToListAsync();
        }

    }
}
