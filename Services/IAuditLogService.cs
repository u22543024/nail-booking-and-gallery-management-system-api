using NailBookingAndGalleryManagementSystemAPI.DTO;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface IAuditLogService
    {
        Task LogAsync(int? userID,string action,string description,string entityName,string entityID);
        Task<List<AuditLogDTO>> GetAllAsync();
    }
}
