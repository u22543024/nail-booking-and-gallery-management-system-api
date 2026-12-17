using Microsoft.EntityFrameworkCore;
using NailBookingAndGalleryManagementSystemAPI.Data;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly NailDbContext _context;

        public AuditLogRepository(NailDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AuditLog auditLog)
        {
            await _context.AuditLog.AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task<List<AuditLog>> GetAllAsync()
        {
            return await _context.AuditLog
                .AsNoTracking()
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }
    }
}

