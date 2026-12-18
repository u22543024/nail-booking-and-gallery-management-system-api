using System.ComponentModel.DataAnnotations.Schema;

namespace NailBookingAndGalleryManagementSystemAPI.Models
{
    [Table("PasswordResetToken", Schema = "Data")]
    public class PasswordResetToken
    {
        public int TokenID { get; set; }
        public int UserID { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedDate {  get; set; }
    }
}
