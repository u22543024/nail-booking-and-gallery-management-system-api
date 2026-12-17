using NailBookingAndGalleryManagementSystemAPI.DTO;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface IAvailabilityService
    {
        Task<IEnumerable<TimeOnly>> GetAvailableSlotsAsync(DateOnly date, int durationMinutes);
        Task<List<WeeklyAvailabilityDTO>> GetWeeklyAvailabilityAsync(DateOnly weekStart,int durationMinutes);
    }
}
