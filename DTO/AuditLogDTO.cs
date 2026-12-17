namespace NailBookingAndGalleryManagementSystemAPI.DTO
{
    public class AuditLogDTO
    {
        public int AuditLogID { get; set; }
        public int? UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityID { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}
