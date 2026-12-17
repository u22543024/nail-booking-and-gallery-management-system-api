using System.ComponentModel.DataAnnotations;

namespace NailBookingAndGalleryManagementSystemAPI.DTO
{
    public class UpdateAppointmentStatusDTO
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
