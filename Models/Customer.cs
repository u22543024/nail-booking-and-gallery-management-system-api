using System.ComponentModel.DataAnnotations.Schema;

namespace NailBookingAndGalleryManagementSystemAPI.Models
{
    [Table("Customer", Schema = "Data")]
    public class Customer
    {
        public int CustomerID { get; set; }
        public int? UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; } 

        // Navigation properties 
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public User? User { get; set; }
    }
}
