using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Services;
using System.Security.Claims;

namespace NailBookingAndGalleryManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IUserService _userService;

        public CustomersController(ICustomerService customerService, IUserService userService)
        {
            _customerService = customerService;
            _userService = userService;
        }

        // GET: api/Customers
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerService.GetAllCustomersAsync();

            return Ok(customers);
        }

        // GET: api/Customers/5
        [HttpGet("{customerId:int}")]
        public async Task<IActionResult> GetCustomerById(int customerId)
        {
            var customer = await _customerService.GetCustomerByIdAsync(customerId);

            if (customer == null)
                return NotFound(new { message = "Customer not found." });

            return Ok(customer);
        }

        // GET: api/Customers/search?search=Nokuthula
        [HttpGet("search")]
        public async Task<IActionResult> SearchCustomers([FromQuery] string search)
        {
            var customers = await _customerService.SearchCustomersAsync(search);

            return Ok(customers);
        }

        // GET: api/Customers/5/appointments
        [HttpGet("{customerId:int}/appointments")]
        public async Task<IActionResult> GetCustomerAppointments(int customerId)
        {
            try
            {
                var appointments =
                    await _customerService.GetCustomerAppointmentsAsync(customerId);

                var appointmentDTOs = appointments.Select(appointment =>
                    new CustomerAppointmentDTO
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

                return Ok(appointmentDTOs);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        private int GetLoggedInUserID()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userID, out int id))
                throw new UnauthorizedAccessException("Invalid user identity.");

            return id;
        }
        // GET: api/Customers/my-appointments
        [Authorize(Roles = "Customer")]
        [HttpGet("my-appointments")]
        public async Task<IActionResult> GetMyAppointments()
        {
            try
            {
                int userID = GetLoggedInUserID();

                IEnumerable<CustomerAppointmentDTO> appointments =
                    await _customerService.GetCustomerAppointmentsByUserIdAsync(userID);

                return Ok(appointments);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
        // GET: api/Customers/my-profile
        [Authorize(Roles = "Customer")]
        [HttpGet("my-profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            try
            {
                int userID = GetLoggedInUserID();

                var profile = await _userService.GetCustomerProfileAsync(userID);

                return Ok(profile);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // PUT: api/Customers/my-profile
        [Authorize(Roles = "Customer")]
        [HttpPut("my-profile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateCustomerProfileDTO request)
        {
            try
            {
                int userID = GetLoggedInUserID();

                await _userService.UpdateCustomerProfileAsync(userID, request);

                return Ok(new
                {
                    message = "Your profile has been updated successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}

