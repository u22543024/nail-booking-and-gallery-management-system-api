using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Services;

namespace NailBookingAndGalleryManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IAuditLogService _auditLogService;

        public AuthController(IAuthService authService, IAuditLogService auditLogService)
        {
            _authService = authService;
            _auditLogService = auditLogService;
        }

        // POST: api/Auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO request)
        {
            try
            {
                var result = await _authService.RegisterAsync(request);
                await _auditLogService.LogAsync(
                   result.UserID,
                   "Registered",
                   $"New account registered for {result.FullName}.",
                   "User",
                   result.UserID.ToString()
               );

                return Ok(new
                {
                    message = "Account created successfully.",
                    data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO request)
        {
            try
            {
                var result = await _authService.LoginAsync(request);
                await _auditLogService.LogAsync(
                   result.UserID,
                   "Login",
                   $"User {result.FullName} logged into the system.",
                   "User",
                   result.UserID.ToString()
               );

                return Ok(new
                {
                    message = "Login successful.",
                    data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException)
            {
                return StatusCode(500, new
                {
                    message = "An authentication configuration error occurred."
                });
            }
        }
    }
}
