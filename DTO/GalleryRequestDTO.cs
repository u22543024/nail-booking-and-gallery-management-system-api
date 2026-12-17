using System.ComponentModel.DataAnnotations;

namespace NailBookingAndGalleryManagementSystemAPI.DTO
{
    public class GalleryRequestDTO
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }
    }
}
