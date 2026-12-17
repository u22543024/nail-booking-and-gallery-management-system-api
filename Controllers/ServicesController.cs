using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using NailBookingAndGalleryManagementSystemAPI.DTO;
using Microsoft.AspNetCore.Mvc;
using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Services;
using System.Security.Claims;

namespace NailBookingAndGalleryManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceService _serviceService;
        private readonly IAuditLogService _auditLogService;

        public ServicesController(IServiceService serviceService, IAuditLogService auditLogService)
        {
            _serviceService = serviceService;
            _auditLogService = auditLogService;
        }
        private int GetLoggedInUserID()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userID, out int id))
                throw new UnauthorizedAccessException("Invalid user identity.");

            return id;
        }
        // GET: api/Services
        [HttpGet]
        public async Task<IActionResult> GetAllServices()
        {
            var services = await _serviceService.GetAllServicesAsync();

            return Ok(services);
        }

        // GET: api/Services/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveServices()
        {
            var services = await _serviceService.GetActiveServicesAsync();

            return Ok(services);
        }

        // GET: api/Services/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetServiceById(int id)
        {
            var service = await _serviceService.GetServiceByIdAsync(id);

            if (service == null)
            {
                return NotFound(new
                {
                    message = "Service not found."
                });
            }

            return Ok(service);
        }

        // POST: api/Services
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddService([FromBody] Service service)
        {
            try
            {
                var createdService = await _serviceService.AddServiceAsync(service);
                int userID = GetLoggedInUserID();

                await _auditLogService.LogAsync(
                    userID,
                    "Created",
                    $"New service '{createdService.ServiceName}' was added.",
                    "Service",
                    createdService.ServiceID.ToString()
                );

                return CreatedAtAction(
                    nameof(GetServiceById),
                    new { id = createdService.ServiceID },
                    createdService
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/Services/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateService(int id,[FromBody] Service service)
        {
            try
            {
                var updatedService = await _serviceService.UpdateServiceAsync(id, service);

                if (updatedService == null)
                {
                    return NotFound(new
                    {
                        message = "Service not found."
                    });
                }

                int userID = GetLoggedInUserID();

                await _auditLogService.LogAsync(
                    userID,
                    "Updated",
                    $"Service '{updatedService.ServiceName}' was updated.",
                    "Service",
                    id.ToString()
                );

                return Ok(updatedService);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PATCH: api/Services/5/deactivate
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateService(int id)
        {
            bool deactivated = await _serviceService.DeactivateServiceAsync(id);

            if (!deactivated)
            {
                return NotFound(new
                {
                    message = "Service not found."
                });
            }
            int userID = GetLoggedInUserID();

            await _auditLogService.LogAsync(
                userID,
                "Deactivated",
                $"Service with ID {id} was deactivated.",
                "Service",
                id.ToString()
            );

            return Ok(new
            {
                message = "Service deactivated successfully."
            });
        }
    }
}

