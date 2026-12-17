using Microsoft.EntityFrameworkCore;
using NailBookingAndGalleryManagementSystemAPI.Data;
using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly NailDbContext _context;

        public AppointmentRepository(NailDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Appointment>> GetAllAsync()
        {
            return await _context.Appointment
                .Include(x => x.Customer)
                .Include(x => x.AppointmentServices)
                .ThenInclude(x => x.Service)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int appointmentId)
        {
            return await _context.Appointment
                .Include(x => x.Customer)
                .Include(x => x.AppointmentServices)
                .ThenInclude(x => x.Service)
                .FirstOrDefaultAsync(x => x.AppointmentID == appointmentId);
        }

        public async Task<IEnumerable<Appointment>> GetByDateAsync(DateOnly date)
        {
            return await _context.Appointment
                .Where(x => x.AppointmentDate == date)
                .Include(x => x.Customer)
                .Include(x => x.AppointmentServices)
                .ThenInclude(x => x.Service)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> HasOverlappingAppointmentAsync(DateOnly date,TimeOnly startTime,TimeOnly endTime)
        {
            return await _context.Appointment.AnyAsync(x =>
                x.AppointmentDate == date &&
                x.Status != "Cancelled" &&
                x.Status != "Rejected" &&
                startTime < x.EndTime &&
                endTime > x.StartTime);
        }

        public async Task<Appointment> AddAsync(Appointment appointment)
        {
            await _context.Appointment.AddAsync(appointment);
            await _context.SaveChangesAsync();

            var savedAppointment = await _context.Appointment
                .Include(x => x.Customer)
                .Include(x => x.AppointmentServices)
                .ThenInclude(x => x.Service)
                .FirstOrDefaultAsync(x => x.AppointmentID == appointment.AppointmentID);

            return savedAppointment!;
        }

        public async Task UpdateAsync(Appointment appointment)
        {
            _context.Appointment.Update(appointment);
            await _context.SaveChangesAsync();
        }
    }
}
