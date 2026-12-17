using System.ComponentModel.DataAnnotations;

namespace NailBookingAndGalleryManagementSystemAPI.DTO
{
    public class BusinessHourRequestDTO
    {
        [Range(0, 6)]
        public int DayOfWeek { get; set; }

        public TimeOnly OpeningTime { get; set; }

        public TimeOnly ClosingTime { get; set; }

        public bool IsClosed { get; set; }

        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        [MaxLength(100)]
        public string? ModifiedBy { get; set; }
    }
}
