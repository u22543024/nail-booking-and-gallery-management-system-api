using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface IBusinessHourService
    {
        Task<IEnumerable<BusinessHour>> GetAllBusinessHoursAsync();

        Task<BusinessHour?> GetBusinessHourByDayAsync(int dayOfWeek);

        Task<BusinessHour> AddBusinessHourAsync(BusinessHour businessHour);

        Task<bool> UpdateBusinessHourAsync(int dayOfWeek,BusinessHour updatedBusinessHour);
    }
}
