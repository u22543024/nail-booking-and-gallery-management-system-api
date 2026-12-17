namespace NailBookingAndGalleryManagementSystemAPI.DTO
{
    public class AppointmentResponseDTO
    {
        public int AppointmentID { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public DateOnly AppointmentDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string Notes { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

        public List<AppointmentServiceResponseDTO> Services { get; set; } = new();
    }

    public class AppointmentServiceResponseDTO
    {
        public int ServiceID { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public decimal PriceAtBooking { get; set; }

        public int DurationAtBooking { get; set; }
    }
}
