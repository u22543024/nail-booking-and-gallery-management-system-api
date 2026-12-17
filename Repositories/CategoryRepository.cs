using Microsoft.EntityFrameworkCore;
using NailBookingAndGalleryManagementSystemAPI.Data;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly NailDbContext _context;

        public CategoryRepository(NailDbContext context)
        {
            _context = context;
        }

        // GET: All categories
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Category.AsNoTracking().ToListAsync();
        }

        // GET: Active categories
        public async Task<IEnumerable<Category>> GetActiveAsync()
        {
            return await _context.Category.Where(x => x.IsActive).AsNoTracking().ToListAsync();
        }

        // GET: Category by ID
        public async Task<Category?> GetByIdAsync(int categoryId)
        {
            return await _context.Category.FirstOrDefaultAsync(x => x.CategoryID == categoryId);
        }

        // POST: Add category
        public async Task<Category> AddAsync(Category category)
        {
            await _context.Category.AddAsync(category);
            await _context.SaveChangesAsync();

            return category;
        }

        // PUT: Update category
        public async Task UpdateAsync(Category category)
        {
            _context.Category.Update(category);
            await _context.SaveChangesAsync();
        }

        // Check for duplicate category names
        public async Task<bool> ExistsByNameAsync(string categoryName,int? excludeCategoryID = null)
        {
            return await _context.Category.AnyAsync(x => x.CategoryName.ToLower() == categoryName.ToLower() &&(!excludeCategoryID.HasValue || x.CategoryID != excludeCategoryID.Value));
        }

        // Check whether category has active services
        public async Task<bool> HasActiveServicesAsync(int categoryId)
        {
            return await _context.Service.AnyAsync(x =>x.CategoryID == categoryId && x.IsActive);
        }
    }
}

