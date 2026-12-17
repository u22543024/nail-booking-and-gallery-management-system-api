using System.ComponentModel.DataAnnotations.Schema;

namespace NailBookingAndGalleryManagementSystemAPI.Models
{
    [Table("AppointmentService", Schema = "Data")]
    public class AppointmentService
    {
        public int AppointmentServiceID { get; set; }   
        public int AppointmentID { get; set; }
        public int ServiceID { get; set; }  
        public decimal PriceAtBooking { get; set; }
        public int DurationAtBooking { get; set; }

        //Navigation properties
        public Appointment? Appointment { get; set; }
        public Service? Service { get; set; } 
    }
}
