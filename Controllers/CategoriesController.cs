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
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IAuditLogService _auditLogService;

        public CategoriesController(ICategoryService categoryService,IAuditLogService auditLogService)
        {
            _categoryService = categoryService;
            _auditLogService = auditLogService;
        }

        private int GetLoggedInUserID()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userID, out int id))
                throw new UnauthorizedAccessException("Invalid user identity.");

            return id;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();

            return Ok(categories);
        }

        // GET: api/Categories/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveCategories()
        {
            var categories = await _categoryService.GetActiveCategoriesAsync();

            return Ok(categories);
        }

        // GET: api/Categories/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Category not found."
                });
            }

            return Ok(category);
        }

        // POST: api/Categories
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] Category category)
        {
            try
            {
                var createdCategory =
                    await _categoryService.AddCategoryAsync(category);

                int userID = GetLoggedInUserID();

                await _auditLogService.LogAsync(
                    userID,
                    "Created",
                    $"New category '{createdCategory.CategoryName}' was added.",
                    "Category",
                    createdCategory.CategoryID.ToString()
                );

                return CreatedAtAction(
                    nameof(GetCategoryById),
                    new { id = createdCategory.CategoryID },
                    createdCategory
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

        // PUT: api/Categories/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(
            int id,
            [FromBody] Category category)
        {
            try
            {
                bool updated = await _categoryService.UpdateCategoryAsync(id, category);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Category not found."
                    });
                }

                int userID = GetLoggedInUserID();

                await _auditLogService.LogAsync(
                    userID,
                    "Updated",
                    $"Category '{category.CategoryName}' was updated.",
                    "Category",
                    id.ToString()
                );

                return Ok(new
                {
                    message = "Category updated successfully."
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

        // PATCH: api/Categories/5/deactivate
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateCategory(int id)
        {
            try
            {
                bool deactivated =
                    await _categoryService.DeactivateCategoryAsync(id);

                if (!deactivated)
                {
                    return NotFound(new
                    {
                        message = "Category not found."
                    });
                }

                int userID = GetLoggedInUserID();

                await _auditLogService.LogAsync(
                    userID,
                    "Deactivated",
                    $"Category with ID {id} was deactivated.",
                    "Category",
                    id.ToString()
                );

                return Ok(new
                {
                    message = "Category deactivated successfully."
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
    }
}

