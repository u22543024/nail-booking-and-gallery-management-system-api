using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Services;

namespace NailBookingAndGalleryManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactUsController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public ContactUsController(IEmailService emailService) 
        {
            _emailService = emailService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] ContactMessageRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _emailService.SendContactMessageAsync(
                    request.FullName,
                    request.Email,
                    request.Phone,
                    request.Subject,
                    request.Message);

                return Ok(new
                {
                    message = "Your message has been sent successfully!"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Unable to send your message. Please try again later."
                });
            }
        }
    }
}

