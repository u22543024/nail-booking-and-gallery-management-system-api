using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllAsync();

        Task<Customer?> GetByIdAsync(int customerId);

        Task<Customer?> GetByEmailAsync(string email);
        Task<Customer?> GetByUserIdAsync(int userID);
        Task<Customer> AddAsync(Customer customer);

        Task UpdateAsync(Customer customer);
        Task<IEnumerable<Customer>> SearchAsync(string search);

        Task<IEnumerable<Appointment>> GetAppointmentsAsync(int customerId);
    }
}
