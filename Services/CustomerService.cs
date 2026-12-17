using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Repositories;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _customerRepository.GetAllAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int customerId)
        {
            return await _customerRepository.GetByIdAsync(customerId);
        }
        public async Task<Customer?> GetCustomerByUserIdAsync(int userID)
        {
            return await _customerRepository.GetByUserIdAsync(userID);
        }
        public async Task<IEnumerable<Customer>> SearchCustomersAsync(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return await _customerRepository.GetAllAsync();

            return await _customerRepository.SearchAsync(search.Trim());
        }

        public async Task<IEnumerable<Appointment>> GetCustomerAppointmentsAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null)
                throw new KeyNotFoundException(
                    $"Customer with ID {customerId} was not found.");

            return await _customerRepository.GetAppointmentsAsync(customerId);
        }
        public async Task<IEnumerable<CustomerAppointmentDTO>> GetCustomerAppointmentsByUserIdAsync(int userID)
        {
            var customer = await _customerRepository.GetByUserIdAsync(userID);

            if (customer == null)
                throw new KeyNotFoundException(
                    "Your customer profile could not be found.");

            var appointments = await _customerRepository
                .GetAppointmentsAsync(customer.CustomerID);

            return appointments.Select(appointment => new CustomerAppointmentDTO
            {
                AppointmentID = appointment.AppointmentID,
                AppointmentDate = appointment.AppointmentDate,
                StartTime = appointment.StartTime,
                EndTime = appointment.EndTime,
                Status = appointment.Status,
                Notes = appointment.Notes,

                Services = appointment.AppointmentServices.Select(service =>
                    new CustomerAppointmentServiceDTO
                    {
                        ServiceID = service.ServiceID,
                        ServiceName = service.Service?.ServiceName ?? string.Empty,
                        PriceAtBooking = service.PriceAtBooking,
                        DurationAtBooking = service.DurationAtBooking
                    }).ToList()

            }).ToList();
        }
    }

}

