namespace NailBookingAndGalleryManagementSystemAPI.DTO
{
    public class WeeklyAvailabilityDTO
    {
        public DateOnly Date { get; set; }

        public string DayName { get; set; } = string.Empty;

        public bool IsClosed { get; set; }

        public List<AvailabilitySlotDTO> Slots { get; set; } = new();
    }
    public class AvailabilitySlotDTO
    {
        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string Status { get; set; } = string.Empty;

        public bool IsSelectable { get; set; }
    }
}
