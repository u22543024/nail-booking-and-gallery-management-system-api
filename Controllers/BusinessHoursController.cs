using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Services;
using System.Security.Claims;

namespace NailBookingAndGalleryManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessHoursController : ControllerBase
    {
        private readonly IBusinessHourService _businessHourService;
        private readonly IAuditLogService _auditLogService;

        public BusinessHoursController(IBusinessHourService businessHourService, IAuditLogService auditLogService)
        {
            _businessHourService = businessHourService;
            _auditLogService = auditLogService;
        }
        private int GetLoggedInUserID()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userID, out int id))
                throw new UnauthorizedAccessException("Invalid user identity.");

            return id;
        }

        // GET: api/BusinessHours
        [HttpGet]
        public async Task<IActionResult> GetAllBusinessHours()
        {
            var businessHours =await _businessHourService.GetAllBusinessHoursAsync();

            return Ok(businessHours);
        }

        // GET: api/BusinessHours/1
        [HttpGet("{dayOfWeek:int}")]
        public async Task<IActionResult> GetBusinessHourByDay(int dayOfWeek)
        {
            try
            {
                var businessHour =
                    await _businessHourService.GetBusinessHourByDayAsync(dayOfWeek);

                if (businessHour == null)
                {
                    return NotFound(new
                    {
                        message = "Business hours not found for this day."
                    });
                }

                return Ok(businessHour);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/BusinessHours
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddBusinessHour([FromBody] BusinessHour businessHour)
        {
            try
            {
                businessHour.BusinessHourID = 0;
                businessHour.CreatedDate = DateTime.UtcNow;

                var createdBusinessHour =
                    await _businessHourService.AddBusinessHourAsync(businessHour);
                int userID = GetLoggedInUserID();

                await _auditLogService.LogAsync(
                    userID,
                    "Created",
                    $"Business hours created for {(DayOfWeek)createdBusinessHour.DayOfWeek}.",
                    "BusinessHour",
                    createdBusinessHour.BusinessHourID.ToString()
                );

                return CreatedAtAction(
                    nameof(GetBusinessHourByDay),
                    new { dayOfWeek = createdBusinessHour.DayOfWeek },
                    createdBusinessHour);
            }
            catch (ArgumentException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT: api/BusinessHours/1
        [Authorize(Roles = "Admin")]
        [HttpPut("{dayOfWeek:int}")]
        public async Task<IActionResult> UpdateBusinessHour(int dayOfWeek,[FromBody] BusinessHour updatedBusinessHour)
        {
            try
            {
                bool updated =
                    await _businessHourService.UpdateBusinessHourAsync(
                        dayOfWeek, updatedBusinessHour);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Business hours not found for this day."
                    });
                }
                int userID = GetLoggedInUserID();

                await _auditLogService.LogAsync(
                    userID,
                    "Updated",
                    $"Business hours updated for {(DayOfWeek)dayOfWeek}.",
                    "BusinessHour",
                    dayOfWeek.ToString()
                );

                return Ok(new
                {
                    message = "Business hours updated successfully."
                });
            }
            catch (ArgumentException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
