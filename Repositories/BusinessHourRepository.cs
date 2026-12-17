using Microsoft.EntityFrameworkCore;
using NailBookingAndGalleryManagementSystemAPI.Data;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public class BusinessHourRepository : IBusinessHourRepository
    {
        private readonly NailDbContext _context;

        public BusinessHourRepository(NailDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BusinessHour>> GetAllAsync()
        {
            return await _context.BusinessHour
                .AsNoTracking()
                .OrderBy(x => x.DayOfWeek)
                .ToListAsync();
        }

        public async Task<BusinessHour?> GetByDayAsync(int dayOfWeek)
        {
            return await _context.BusinessHour.FirstOrDefaultAsync(x => x.DayOfWeek == dayOfWeek);
        }

        public async Task<BusinessHour> AddAsync(BusinessHour businessHour)
        {
            await _context.BusinessHour.AddAsync(businessHour);
            await _context.SaveChangesAsync();

            return businessHour;
        }

        public async Task UpdateAsync(BusinessHour businessHour)
        {
            _context.BusinessHour.Update(businessHour);
            await _context.SaveChangesAsync();
        }
    }
}
