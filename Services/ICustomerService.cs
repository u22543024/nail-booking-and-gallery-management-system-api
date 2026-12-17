using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllCustomersAsync();

        Task<Customer?> GetCustomerByIdAsync(int customerId);
        Task<IEnumerable<Customer>> SearchCustomersAsync(string search);

        Task<IEnumerable<Appointment>> GetCustomerAppointmentsAsync(int customerId);
        Task<Customer?> GetCustomerByUserIdAsync(int userID);

        Task<IEnumerable<CustomerAppointmentDTO>> GetCustomerAppointmentsByUserIdAsync(int userID);
    }
}
