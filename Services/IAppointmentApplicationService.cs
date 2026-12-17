using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface IAppointmentApplicationService
    {
        Task<IEnumerable<Appointment>> GetAllAppointmentsAsync();

        Task<Appointment?> GetAppointmentByIdAsync(int appointmentId);

        Task<IEnumerable<Appointment>> GetAppointmentsByDateAsync(DateOnly date);

        Task<Appointment> CreateAppointmentAsync(CreateAppointmentDTO request, int? userID = null);

        Task<bool> UpdateAppointmentStatusAsync(int appointmentId, string status);
    }
}
