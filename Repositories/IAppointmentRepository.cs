using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public interface IAppointmentRepository
    {
        Task<IEnumerable<Appointment>> GetAllAsync();

        Task<Appointment?> GetByIdAsync(int appointmentId);

        Task<IEnumerable<Appointment>> GetByDateAsync(DateOnly date);

        Task<bool> HasOverlappingAppointmentAsync(DateOnly date,TimeOnly startTime,TimeOnly endTime);

        Task<Appointment> AddAsync(Appointment appointment);

        Task UpdateAsync(Appointment appointment);
    }
}
