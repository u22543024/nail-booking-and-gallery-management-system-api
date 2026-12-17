using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Repositories;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogService(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public async Task LogAsync(int? userID,string action,string description,string entityName,string entityID)
        {
            var auditLog = new AuditLog
            {
                UserID = userID,
                Action = action,
                Description = description,
                EntityName = entityName,
                EntityID = entityID,
                CreatedDate = DateTime.UtcNow
            };

            await _auditLogRepository.AddAsync(auditLog);
        }

        public async Task<List<AuditLogDTO>> GetAllAsync()
        {
            var auditLogs = await _auditLogRepository.GetAllAsync();

            return auditLogs.Select(a => new AuditLogDTO
            {
                AuditLogID = a.AuditLogID,
                UserID = a.UserID,
                UserName = a.User?.FullName ?? "Unknown User",
                UserEmail = a.User?.Email ?? string.Empty,
                Action = a.Action,
                Description = a.Description,
                EntityName = a.EntityName,
                EntityID = a.EntityID,
                CreatedDate = a.CreatedDate
            }).ToList();
        }
    }
}

