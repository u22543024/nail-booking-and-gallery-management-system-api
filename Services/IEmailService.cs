namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface IEmailService
    {
        Task SendContactMessageAsync(string fullName,string email,string phone,string subject,string message);
        Task SendAppointmentConfirmationAsync(string fullName,string customerEmail,DateOnly appointmentDate,TimeOnly startTime,TimeOnly endTime,IEnumerable<(string ServiceName, decimal Price)> services);
        Task SendPasswordResetEmailAsync(string customerEmail, string customerName, string resetLink);
    }
}
