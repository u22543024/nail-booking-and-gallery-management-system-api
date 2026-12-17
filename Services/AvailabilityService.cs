
using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Repositories;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class AvailabilityService : IAvailabilityService
    {
        private readonly IBusinessHourRepository _businessHourRepository;
        private readonly IAppointmentRepository _appointmentRepository;

        public AvailabilityService(
            IBusinessHourRepository businessHourRepository,
            IAppointmentRepository appointmentRepository)
        {
            _businessHourRepository = businessHourRepository;
            _appointmentRepository = appointmentRepository;
        }

        // Get available appointment start times for one day.
        public async Task<IEnumerable<TimeOnly>> GetAvailableSlotsAsync(DateOnly date,int durationMinutes)
        {
            if (date < DateOnly.FromDateTime(DateTime.Today))
                return Enumerable.Empty<TimeOnly>();

            if (durationMinutes <= 0)
                throw new ArgumentException("Invalid appointment duration.");

            var businessHours = await _businessHourRepository
                .GetByDayAsync((int)date.DayOfWeek);

            if (businessHours == null || businessHours.IsClosed)
                return Enumerable.Empty<TimeOnly>();

            var openingTime = businessHours.OpeningTime;
            var closingTime = businessHours.ClosingTime;

            if (closingTime <= openingTime)
                return Enumerable.Empty<TimeOnly>();

            var appointments = await _appointmentRepository
                .GetByDateAsync(date);

            var availableSlots = new List<TimeOnly>();

            var currentTime = openingTime;

            // Generate a slot every 30 minutes.
            while (currentTime.AddMinutes(durationMinutes) <= closingTime)
            {
                var endTime = currentTime.AddMinutes(durationMinutes);

                bool overlaps = appointments.Any(x =>
                    x.Status != "Cancelled" &&
                    x.Status != "Rejected" &&
                    currentTime < x.EndTime &&
                    endTime > x.StartTime);

                if (!overlaps)
                    availableSlots.Add(currentTime);

                currentTime = currentTime.AddMinutes(30);
            }

            return availableSlots;
        }

        // Get availability for an entire week (Monday to Sunday).
        public async Task<List<WeeklyAvailabilityDTO>> GetWeeklyAvailabilityAsync(DateOnly weekStart,int durationMinutes)
        {
            if (durationMinutes <= 0)
                throw new ArgumentException("Invalid appointment duration.");

            // Normalize the supplied date to Monday.
            int daysFromMonday =
                ((int)weekStart.DayOfWeek + 6) % 7;

            weekStart = weekStart.AddDays(-daysFromMonday);

            var weeklyAvailability = new List<WeeklyAvailabilityDTO>();

            var today = DateOnly.FromDateTime(DateTime.Today);

            for (int i = 0; i < 7; i++)
            {
                var date = weekStart.AddDays(i);

                var dayAvailability = new WeeklyAvailabilityDTO
                {
                    Date = date,
                    DayName = date.DayOfWeek.ToString()
                };

                // Past dates cannot be booked.
                if (date < today)
                {
                    weeklyAvailability.Add(dayAvailability);
                    continue;
                }

                var businessHours = await _businessHourRepository
                    .GetByDayAsync((int)date.DayOfWeek);

                if (businessHours == null || businessHours.IsClosed)
                {
                    dayAvailability.IsClosed = true;
                    weeklyAvailability.Add(dayAvailability);
                    continue;
                }

                var openingTime = businessHours.OpeningTime;
                var closingTime = businessHours.ClosingTime;

                if (closingTime <= openingTime)
                {
                    dayAvailability.IsClosed = true;
                    weeklyAvailability.Add(dayAvailability);
                    continue;
                }

                var appointments = await _appointmentRepository
                    .GetByDateAsync(date);

                // Generate calendar slots every 30 minutes.
                var currentTime = openingTime;


                while (currentTime.AddMinutes(30) <= closingTime)
                {
                    var visualSlotEnd = currentTime.AddMinutes(30);

                    var appointmentEnd = currentTime.AddMinutes(durationMinutes);

                    // Check whether the slot has already passed today.
                    bool isPastTime =
                        date == today &&
                        currentTime <= TimeOnly.FromDateTime(DateTime.Now);

                    // Check whether the appointment fits within business hours.
                    bool fitsBusinessHours =
                        appointmentEnd <= closingTime;

                    // Check whether the appointment overlaps an existing booking.
                    bool overlaps = fitsBusinessHours &&
                        appointments.Any(x =>
                            x.Status != "Cancelled" &&
                            x.Status != "Rejected" &&
                            currentTime < x.EndTime &&
                            appointmentEnd > x.StartTime);

                    string status;

                    if (isPastTime || !fitsBusinessHours)
                    {
                        status = "Unavailable";
                    }
                    else if (overlaps)
                    {
                        status = "Booked";
                    }
                    else
                    {
                        status = "Available";
                    }

                    dayAvailability.Slots.Add(new AvailabilitySlotDTO
                    {
                        StartTime = currentTime,
                        EndTime = visualSlotEnd,
                        Status = status,
                        IsSelectable = status == "Available"
                    });

                    currentTime = currentTime.AddMinutes(30);
                }


                weeklyAvailability.Add(dayAvailability);
            }

            return weeklyAvailability;
        }
    }
}
