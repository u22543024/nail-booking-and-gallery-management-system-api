using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public interface IBusinessHourRepository
    {
        Task<IEnumerable<BusinessHour>> GetAllAsync();

        Task<BusinessHour?> GetByDayAsync(int dayOfWeek);

        Task<BusinessHour> AddAsync(BusinessHour businessHour);

        Task UpdateAsync(BusinessHour businessHour);
    }
}
