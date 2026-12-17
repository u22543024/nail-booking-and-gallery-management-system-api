using Microsoft.AspNetCore.Authorization;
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
    public class GalleryController : ControllerBase
    {
        private readonly IGalleryService _galleryService;
        private readonly IAuditLogService _auditLogService;

        public GalleryController(IGalleryService galleryService, IAuditLogService auditLogService)
        {
            _galleryService = galleryService;
            _auditLogService = auditLogService;
        }
        private int GetLoggedInUserID()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userID, out int loggedInUserID))
            {
                throw new UnauthorizedAccessException(
                    "Unable to identify the logged-in user.");
            }

            return loggedInUserID;
        }

        // GET: api/Gallery
        [HttpGet]
        public async Task<IActionResult> GetAllGalleryItems()
        {
            var galleryItems =
                await _galleryService.GetAllGalleryItemsAsync();

            return Ok(galleryItems);
        }

        // GET: api/Gallery/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveGalleryItems()
        {
            var galleryItems =
                await _galleryService.GetActiveGalleryItemsAsync();

            return Ok(galleryItems);
        }

        // GET: api/Gallery/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetGalleryItemById(int id)
        {
            var galleryItem =
                await _galleryService.GetGalleryItemByIdAsync(id);

            if (galleryItem == null)
            {
                return NotFound(new
                {
                    message = "Gallery item not found."
                });
            }

            return Ok(galleryItem);
        }

        // POST: api/Gallery
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddGalleryItem(
            [FromForm] GalleryRequestDTO request)
        {
            try
            {
                if (request.ImageFile == null ||
                    request.ImageFile.Length == 0)
                {
                    return BadRequest(new
                    {
                        message = "Please select an image."
                    });
                }

                var gallery = new Gallery
                {
                    Title = request.Title,
                    Description = request.Description,
                    Category = request.Category,
                    IsActive = request.IsActive
                };

                var createdGallery = await _galleryService.AddGalleryItemAsync(gallery, request.ImageFile);
                await _auditLogService.LogAsync(
                    GetLoggedInUserID(),
                    "Created",
                    $"Gallery item '{createdGallery.Title}' was added.",
                    "Gallery",
                    createdGallery.GalleryID.ToString()
                );

                return CreatedAtAction(
                    nameof(GetGalleryItemById),
                    new { id = createdGallery.GalleryID },
                    createdGallery);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/Gallery/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateGalleryItem(
            int id,
            [FromForm] GalleryRequestDTO request)
        {
            try
            {
                var gallery = new Gallery
                {
                    Title = request.Title,
                    Description = request.Description,
                    Category = request.Category,
                    IsActive = request.IsActive,
                    ModifiedBy = request.ModifiedBy
                };

                bool updated =
                    await _galleryService.UpdateGalleryItemAsync(
                        id, gallery, request.ImageFile);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Gallery item not found."
                    });
                }
                await _auditLogService.LogAsync(
                    GetLoggedInUserID(),
                    "Updated",
                    $"Gallery item '{request.Title}' was updated.",
                    "Gallery",
                    id.ToString()
                );

                return Ok(new
                {
                    message = "Gallery item updated successfully."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/Gallery/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGalleryItem(int id)
        {
            bool deleted =
                await _galleryService.DeleteGalleryItemAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Gallery item not found."
                });
            }
            await _auditLogService.LogAsync(
                GetLoggedInUserID(),
                "Deleted",
                $"Gallery item with ID {id} was deleted.",
                "Gallery",
                id.ToString()
            );

            return Ok(new
            {
                message = "Gallery item deleted successfully."
            });
        }
    }
}

