using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NailBookingAndGalleryManagementSystemAPI.Services;

namespace NailBookingAndGalleryManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AvailabilityController : ControllerBase
    {
        private readonly IAvailabilityService _availabilityService;

        public AvailabilityController(IAvailabilityService availabilityService)
        {
            _availabilityService = availabilityService;
        }

        // GET: api/Availability
        [HttpGet("slots")]
        public async Task<IActionResult> GetAvailableSlots([FromQuery] DateOnly date,[FromQuery] int durationMinutes)
        {
            try
            {
                var slots = await _availabilityService.GetAvailableSlotsAsync(
                    date,
                    durationMinutes
                );

                return Ok(slots);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving available time slots."
                });
            }
        }
        // GET: api/Availability/week
        [HttpGet("week")]
        public async Task<IActionResult> GetWeeklyAvailability([FromQuery] DateOnly weekStart,[FromQuery] int durationMinutes)
        {
            try
            {
                var availability =
                    await _availabilityService.GetWeeklyAvailabilityAsync(
                        weekStart,
                        durationMinutes
                    );

                return Ok(availability);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving weekly availability."
                });
            }
        }
    }
}

