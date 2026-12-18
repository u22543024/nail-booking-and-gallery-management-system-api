using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Repositories;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class AppointmentApplicationService : IAppointmentApplicationService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IEmailService _emailService;
        private readonly ILogger<AppointmentApplicationService> _logger;
        private readonly IUserRepository _userRepository;

        public AppointmentApplicationService( 
            IAppointmentRepository appointmentRepository,
            ICustomerRepository customerRepository,
            IServiceRepository serviceRepository, 
            IEmailService emailService,
            IUserRepository userRepository,
            ILogger<AppointmentApplicationService> logger)

        {
            _appointmentRepository = appointmentRepository;
            _customerRepository = customerRepository;
            _serviceRepository = serviceRepository;
            _emailService = emailService;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync()
        {
            return await _appointmentRepository.GetAllAsync();
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int appointmentId)
        {
            return await _appointmentRepository.GetByIdAsync(appointmentId);
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByDateAsync(DateOnly date)
        {
            return await _appointmentRepository.GetByDateAsync(date);
        }

        public async Task<Appointment> CreateAppointmentAsync(CreateAppointmentDTO request,int? userID = null)
        {
            if (request.AppointmentDate < DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Appointment date cannot be in the past.");

            if (request.ServiceIDs == null || request.ServiceIDs.Count == 0)
                throw new ArgumentException("Please select at least one service.");

            if (request.StartTime.Minute % 30 != 0)
                throw new ArgumentException("Appointments must start on a 30-minute interval.");

            var serviceIDs = request.ServiceIDs.Distinct().ToList();

            var selectedServices = new List<Service>();

            foreach (var serviceID in serviceIDs)
            {
                var service = await _serviceRepository.GetByIdAsync(serviceID);

                if (service == null || !service.IsActive)
                    throw new ArgumentException($"Service with ID {serviceID} is unavailable.");

                selectedServices.Add(service);
            }

            // Calculate the combined service duration.
            int totalDuration = selectedServices.Sum(x => x.DurationMinutes);

            TimeOnly endTime = request.StartTime.AddMinutes(totalDuration);

            // Check whether the selected time is already booked.
            bool isBooked = await _appointmentRepository.HasOverlappingAppointmentAsync(request.AppointmentDate,request.StartTime,endTime);

            if (isBooked)
                throw new InvalidOperationException("The selected appointment time is no longer available.");

            Customer? customer;

            if (userID.HasValue)
            {
                // Registered customer: retrieve the account and its linked customer.
                var user = await _userRepository.GetByIdAsync(userID.Value);

                if (user == null)
                    throw new KeyNotFoundException("Your user account could not be found.");

                // Prefer the customer already linked to this user.
                customer = user.Customer!;

                if (customer == null)
                {
                    // Check whether a guest customer already exists with this email.
                    customer = await _customerRepository.GetByEmailAsync(user.Email);

                    if (customer == null)
                    {
                        customer = new Customer
                        {
                            UserID = user.UserID,
                            FullName = user.FullName,
                            Email = user.Email,
                            Phone = user.Phone,
                            CreatedDate = DateTime.UtcNow,
                            CreatedBy = "Customer Booking"
                        };

                        customer = await _customerRepository.AddAsync(customer);
                    }
                    else
                    {
                        // Never link a customer record already owned by another account.
                        if (customer.UserID.HasValue &&
                            customer.UserID.Value != user.UserID)
                        {
                            throw new InvalidOperationException(
                                "This customer record is already linked to another account.");
                        }

                        customer.UserID = user.UserID;
                        customer.FullName = user.FullName;
                        customer.Email = user.Email;
                        customer.Phone = user.Phone;
                        customer.ModifiedDate = DateTime.UtcNow;
                        customer.ModifiedBy = "Customer Booking";

                        await _customerRepository.UpdateAsync(customer);
                    }
                }
                else
                {
                    // Keep the linked customer details consistent with the account.
                    customer.FullName = user.FullName;
                    customer.Email = user.Email;
                    customer.Phone = user.Phone;
                    customer.ModifiedDate = DateTime.UtcNow;
                    customer.ModifiedBy = "Customer Booking";

                    await _customerRepository.UpdateAsync(customer);
                }
            }

            else
            {
                // Guest booking: check whether the email belongs to a registered user.
                var email = request.Email.Trim().ToLowerInvariant();

                var existingUser = await _userRepository.GetByEmailAsync(email);

                if (existingUser != null)
                {
                    throw new InvalidOperationException(
                        "An account already exists with this email address. Please log in before booking.");
                }

                // No registered account exists. Continue with guest booking.
                customer = await _customerRepository.GetByEmailAsync(email);

                if (customer == null)
                {
                    customer = new Customer
                    {
                        FullName = request.FullName.Trim(),
                        Email = email,
                        Phone = request.Phone.Trim(),
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = "Guest Booking"
                    };

                    customer = await _customerRepository.AddAsync(customer);
                }
                else
                {
                    // Do not overwrite details belonging to a registered account.
                    if (customer.UserID.HasValue)
                    {
                        throw new InvalidOperationException(
                            "This customer record is linked to an account. Please log in to book.");
                    }

                    customer.FullName = request.FullName.Trim();
                    customer.Phone = request.Phone.Trim();
                    customer.ModifiedDate = DateTime.UtcNow;
                    customer.ModifiedBy = "Guest Booking";

                    await _customerRepository.UpdateAsync(customer);
                }
            }
            var appointment = new Appointment
            {
                CustomerID = customer.CustomerID,
                AppointmentDate = request.AppointmentDate,
                StartTime = request.StartTime,
                EndTime = endTime,
                Status = "Confirmed",
                Notes = request.Notes,
                CreatedDate = DateTime.Now,
                CreatedBy = customer.FullName,

                AppointmentServices = selectedServices.Select(service =>
                    new Models.AppointmentService
                    {
                        ServiceID = service.ServiceID,
                        PriceAtBooking = service.Price,
                        DurationAtBooking = service.DurationMinutes
                    }).ToList()
            };

            var savedAppointment = await _appointmentRepository.AddAsync(appointment);

            // Send confirmation email without undoing a successfully saved booking.
            try
            {
                var emailServices = selectedServices.Select(service =>
                    (ServiceName: service.ServiceName, Price: service.Price)
                ).ToList();

                await _emailService.SendAppointmentConfirmationAsync(
                    customer.FullName,
                    customer.Email,
                    savedAppointment.AppointmentDate,
                    savedAppointment.StartTime,
                    savedAppointment.EndTime,
                    emailServices
                );

                _logger.LogInformation(
                    "Appointment confirmation email sent to {Email} for appointment {AppointmentID}.",
                    customer.Email,
                    savedAppointment.AppointmentID);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to send appointment confirmation email to {Email} for appointment {AppointmentID}.",
                    customer.Email,
                    savedAppointment.AppointmentID);
            }

            return savedAppointment;
        }
        public async Task<bool> UpdateAppointmentStatusAsync(int appointmentId, string status)
        {
            var appointment = await _appointmentRepository
                .GetByIdAsync(appointmentId);

            if (appointment == null)
                return false;

            var allowedStatuses = new[] { "Pending", "Confirmed", "Cancelled", "Rejected" };

            if (!allowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException("Invalid appointment status.");

            appointment.Status = allowedStatuses.First(
                x => x.Equals(status, StringComparison.OrdinalIgnoreCase));

            await _appointmentRepository.UpdateAsync(appointment);

            return true;
        }
    }
}
