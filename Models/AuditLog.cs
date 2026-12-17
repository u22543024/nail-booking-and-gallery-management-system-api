using System.ComponentModel.DataAnnotations.Schema;

namespace NailBookingAndGalleryManagementSystemAPI.Models
{
    [Table("AuditLog", Schema = "Data")]
    public class AuditLog
    {
        public int AuditLogID { get; set; }
        public int? UserID { get; set; }
        public string Action {  get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityID { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

        // Navigation property
        public User? User { get; set; }
    }
}
