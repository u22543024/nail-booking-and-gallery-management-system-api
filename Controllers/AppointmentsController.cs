using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Services;
using System.Security.Claims;

namespace NailBookingAndGalleryManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentApplicationService _appointmentApplicationService;
        private readonly IAuditLogService _auditLogService;

        public AppointmentsController(IAppointmentApplicationService appointmentApplicationService, IAuditLogService auditLogService)
        {
            _appointmentApplicationService = appointmentApplicationService;
            _auditLogService = auditLogService;
        }

        // GET: api/Appointments
        [HttpGet]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await _appointmentApplicationService.GetAllAppointmentsAsync();
            // Map the appointment entity to a response DTO.
            var response = appointments.Select(appointment =>new AppointmentResponseDTO
            {
                AppointmentID = appointment.AppointmentID,
                AppointmentDate = appointment.AppointmentDate,
                StartTime = appointment.StartTime,
                EndTime = appointment.EndTime,
                Notes = appointment.Notes,
                Status = appointment.Status,
                

                FullName = appointment.Customer?.FullName ?? string.Empty,
                Email = appointment.Customer?.Email ?? string.Empty,
                Phone = appointment.Customer?.Phone ?? string.Empty,

                Services = appointment.AppointmentServices.Select(x =>
                    new AppointmentServiceResponseDTO
                    {
                        ServiceID = x.ServiceID,
                        ServiceName = x.Service?.ServiceName?? string.Empty,
                        PriceAtBooking = x.PriceAtBooking,
                        DurationAtBooking = x.DurationAtBooking
                    }).ToList()
            }).ToList();


            return Ok(response);
        }

        // GET: api/Appointments/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAppointmentById(int id)
        {
            var appointment = await _appointmentApplicationService.GetAppointmentByIdAsync(id);
            
            if (appointment == null)
            {
                return NotFound(new
                {
                    message = "Appointment not found."
                });
            }
            var response = new AppointmentResponseDTO
            {
                AppointmentID = appointment.AppointmentID,
                AppointmentDate = appointment.AppointmentDate,
                StartTime = appointment.StartTime,
                EndTime = appointment.EndTime,
                Notes = appointment.Notes,
                Status = appointment.Status,

                FullName = appointment.Customer?.FullName ?? string.Empty,
                Email = appointment.Customer?.Email ?? string.Empty,
                Phone = appointment.Customer?.Phone ?? string.Empty,

                Services = appointment.AppointmentServices.Select(x =>
                    new AppointmentServiceResponseDTO
                    {
                        ServiceID = x.ServiceID,
                        ServiceName = x.Service?.ServiceName?? string.Empty,
                        PriceAtBooking = x.PriceAtBooking,
                        DurationAtBooking = x.DurationAtBooking
                    }).ToList()
            };


            return Ok(response);
        }

        // GET: api/Appointments/date/2026-12-10
        [HttpGet("date/{date}")]
        public async Task<IActionResult> GetAppointmentsByDate(DateOnly date)
        {
            var appointments = await _appointmentApplicationService.GetAppointmentsByDateAsync(date);

            var response = appointments.Select(appointment =>new AppointmentResponseDTO
               {
                   AppointmentID = appointment.AppointmentID,
                   AppointmentDate = appointment.AppointmentDate,
                   StartTime = appointment.StartTime,
                   EndTime = appointment.EndTime,
                   Notes = appointment.Notes,
                   Status = appointment.Status,

                   FullName = appointment.Customer?.FullName??string.Empty,
                   Email = appointment.Customer?.Email??string.Empty,
                   Phone = appointment.Customer?.Phone??string.Empty,

                   Services = appointment.AppointmentServices.Select(x =>
                       new AppointmentServiceResponseDTO
                       {
                           ServiceID = x.ServiceID,
                           ServiceName = x.Service?.ServiceName?? string.Empty,
                           PriceAtBooking = x.PriceAtBooking,
                           DurationAtBooking = x.DurationAtBooking
                       }).ToList()
               }).ToList();

            return Ok(response);
        }

        // POST: api/Appointments
        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDTO request)
        {
            try
            {
                int? userID = null;

                // Identify the logged-in user, if one exists.
                if (User.Identity?.IsAuthenticated == true)
                {
                    var userIDClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

                    if (!int.TryParse(userIDClaim, out int loggedInUserID))
                    {
                        return Unauthorized(new
                        {
                            message = "Invalid user authentication."
                        });
                    }

                    userID = loggedInUserID;
                }

                var appointment = await _appointmentApplicationService
                    .CreateAppointmentAsync(request, userID);

                await _auditLogService.LogAsync(
                    userID,
                    "Created",
                    $"Appointment booked and confirmed for {appointment.Customer?.FullName ?? request.FullName} on {appointment.AppointmentDate:yyyy-MM-dd} at {appointment.StartTime:HH:mm}.",
                    "Appointment",
                    appointment.AppointmentID.ToString()
                );

                var response = new AppointmentResponseDTO
                {
                    AppointmentID = appointment.AppointmentID,
                    AppointmentDate = appointment.AppointmentDate,
                    StartTime = appointment.StartTime,
                    EndTime = appointment.EndTime,
                    Notes = appointment.Notes,
                    Status = appointment.Status,
                    CreatedDate = DateTime.Now,

                    FullName = appointment.Customer?.FullName ?? string.Empty,
                    Email = appointment.Customer?.Email ?? string.Empty,
                    Phone = appointment.Customer?.Phone ?? string.Empty,

                    Services = appointment.AppointmentServices.Select(x =>
                        new AppointmentServiceResponseDTO
                        {
                            ServiceID = x.ServiceID,
                            ServiceName = x.Service?.ServiceName ?? string.Empty,
                            PriceAtBooking = x.PriceAtBooking,
                            DurationAtBooking = x.DurationAtBooking
                        }).ToList()
                };

                return CreatedAtAction(
                    nameof(GetAppointmentById),
                    new { id = appointment.AppointmentID },
                    response
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // PATCH: api/Appointments/5/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateAppointmentStatus(int id,[FromBody] UpdateAppointmentStatusDTO request)
        {
            try
            {
                bool updated = await _appointmentApplicationService.UpdateAppointmentStatusAsync(
                    id,
                    request.Status
                );

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Appointment not found."
                    });
                }
                int? userID = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out int loggedInUserID) ? loggedInUserID : null;

                await _auditLogService.LogAsync(
                    userID,
                    request.Status,
                    $"Appointment status changed to {request.Status}.",
                    "Appointment",
                    id.ToString()
                );
                return Ok(new
                {
                    message = "Appointment status updated successfully."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}

