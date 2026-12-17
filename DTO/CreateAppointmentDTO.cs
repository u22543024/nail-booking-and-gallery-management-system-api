using System.ComponentModel.DataAnnotations;

namespace NailBookingAndGalleryManagementSystemAPI.DTO
{
    public class CreateAppointmentDTO
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public DateOnly AppointmentDate { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        public string Notes { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<int> ServiceIDs { get; set; } = new();
    }
}
