using System.ComponentModel.DataAnnotations.Schema;

namespace NailBookingAndGalleryManagementSystemAPI.Models
{
    [Table("Category", Schema = "Lookup")]
    public class Category
    {
        public int CategoryID { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property
        public ICollection<Service> Services { get; set; } = new List<Service>();
    }
}
