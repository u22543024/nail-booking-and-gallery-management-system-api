using Microsoft.EntityFrameworkCore;
using NailBookingAndGalleryManagementSystemAPI.Data;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public class GalleryRepository : IGalleryRepository
    {
        private readonly NailDbContext _context;

        public GalleryRepository(NailDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Gallery>> GetAllAsync()
        {
            return await _context.Gallery
                .AsNoTracking()
                .OrderByDescending(g => g.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Gallery>> GetActiveAsync()
        {
            return await _context.Gallery
                .AsNoTracking()
                .Where(g => g.IsActive)
                .OrderByDescending(g => g.CreatedDate)
                .ToListAsync();
        }

        public async Task<Gallery?> GetByIdAsync(int id)
        {
            return await _context.Gallery
                .FirstOrDefaultAsync(g => g.GalleryID == id);
        }

        public async Task<Gallery> AddAsync(Gallery gallery)
        {
            await _context.Gallery.AddAsync(gallery);
            await _context.SaveChangesAsync();

            return gallery;
        }

        public async Task UpdateAsync(Gallery gallery)
        {
            _context.Gallery.Update(gallery);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Gallery gallery)
        {
            _context.Gallery.Remove(gallery);
            await _context.SaveChangesAsync();
        }
    }
}

