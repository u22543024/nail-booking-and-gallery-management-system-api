using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Repositories;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class BusinessHourService : IBusinessHourService
    {
        private readonly IBusinessHourRepository _businessHourRepository;

        public BusinessHourService(IBusinessHourRepository businessHourRepository)
        {
            _businessHourRepository = businessHourRepository;
        }

        public async Task<IEnumerable<BusinessHour>> GetAllBusinessHoursAsync()
        {
            return await _businessHourRepository.GetAllAsync();
        }

        public async Task<BusinessHour?> GetBusinessHourByDayAsync(int dayOfWeek)
        {
            ValidateDay(dayOfWeek);

            return await _businessHourRepository.GetByDayAsync(dayOfWeek);
        }

        public async Task<BusinessHour> AddBusinessHourAsync(BusinessHour businessHour)
        {
            ValidateBusinessHour(businessHour);

            var existingBusinessHour =await _businessHourRepository.GetByDayAsync(businessHour.DayOfWeek);

            if (existingBusinessHour != null)
            {
                throw new ArgumentException("Business hours for this day already exist.");
            }

            businessHour.CreatedDate = DateTime.UtcNow;

            return await _businessHourRepository.AddAsync(businessHour);
        }

        public async Task<bool> UpdateBusinessHourAsync(int dayOfWeek,BusinessHour updatedBusinessHour)
        {
            ValidateDay(dayOfWeek);
            ValidateBusinessHour(updatedBusinessHour);

            var existingBusinessHour =
                await _businessHourRepository.GetByDayAsync(dayOfWeek);

            if (existingBusinessHour == null)
                return false;

            // Check whether another record already uses the new day.
            var duplicateDay =  await _businessHourRepository.GetByDayAsync(updatedBusinessHour.DayOfWeek);

            if (duplicateDay != null &&duplicateDay.BusinessHourID != existingBusinessHour.BusinessHourID)
            {
                throw new ArgumentException("Business hours for this day already exist.");
            }

            existingBusinessHour.DayOfWeek = updatedBusinessHour.DayOfWeek;
            existingBusinessHour.OpeningTime = updatedBusinessHour.OpeningTime;
            existingBusinessHour.ClosingTime = updatedBusinessHour.ClosingTime;
            existingBusinessHour.IsClosed = updatedBusinessHour.IsClosed;
            existingBusinessHour.ModifiedDate = DateTime.UtcNow;
            existingBusinessHour.ModifiedBy = updatedBusinessHour.ModifiedBy;

            await _businessHourRepository.UpdateAsync(existingBusinessHour);

            return true;
        }

        private static void ValidateBusinessHour(BusinessHour businessHour)
        {
            ValidateDay(businessHour.DayOfWeek);

            if (!businessHour.IsClosed &&businessHour.OpeningTime >= businessHour.ClosingTime)
            {
                throw new ArgumentException("Closing time must be later than opening time.");
            }
        }

        private static void ValidateDay(int dayOfWeek)
        {
            if (dayOfWeek < 0 || dayOfWeek > 6)
            {
                throw new ArgumentException("Day of week must be between 0 and 6.");
            }
        }
    }
}

