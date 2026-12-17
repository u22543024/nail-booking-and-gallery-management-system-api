using Microsoft.EntityFrameworkCore;
using NailBookingAndGalleryManagementSystemAPI.Data;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly NailDbContext _context;

        public ServiceRepository(NailDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Service>> GetAllAsync()
        {
            return await _context.Service.Include(x => x.Category).AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<Service>> GetActiveServicesAsync()
        {
            return await _context.Service.Include(x => x.Category).Where(x => x.IsActive).AsNoTracking().ToListAsync();
        }

        public async Task<Service?> GetByIdAsync(int serviceId)
        {
            return await _context.Service.Include(x => x.Category).FirstOrDefaultAsync(x => x.ServiceID == serviceId);
        }

        public async Task<Service> AddAsync(Service service)
        {
            await _context.Service.AddAsync(service);
            await _context.SaveChangesAsync();

            return await _context.Service.Include(x => x.Category).FirstAsync(x => x.ServiceID == service.ServiceID); ;
        }

        public async Task UpdateAsync(Service service)
        {
            _context.Service.Update(service);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Service service)
        {
            _context.Service.Remove(service);
            await _context.SaveChangesAsync();
        }
    }
}
