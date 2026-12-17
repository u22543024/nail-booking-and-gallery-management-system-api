namespace NailBookingAndGalleryManagementSystemAPI.DTO
{
    public class CustomerAppointmentDTO
    {
        public int AppointmentID { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }

        public List<CustomerAppointmentServiceDTO> Services { get; set; } = new();
    }

    public class CustomerAppointmentServiceDTO
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal PriceAtBooking { get; set; }
        public int DurationAtBooking { get; set; }
    }
}
