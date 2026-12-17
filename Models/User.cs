using System.ComponentModel.DataAnnotations.Schema;

namespace NailBookingAndGalleryManagementSystemAPI.Models
{
    [Table("User", Schema = "Data")]
    public class User
    {
        public int UserID { get; set; }
        public int RoleID {  get; set; }
        public string FullName { get; set; }    = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsActive {  get; set; }
        public DateTime CreatedDate { get; set; } 
        public DateTime? ModifiedDate { get; set; }

        // Navigation properties
        public Role? Role { get; set; }
        public Customer? Customer { get; set; }
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    }
}
