using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendContactMessageAsync(string fullName,string email,string phone,string subject,string message)
        {
            var settings = _configuration.GetSection("EmailSettings");

            // Retrieve and validate configuration values.
            string smtpServer = GetRequiredSetting(settings, "SmtpServer");
            string senderName = GetRequiredSetting(settings, "SenderName");
            string senderEmail = GetRequiredSetting(settings, "SenderEmail");
            string recipientEmail = GetRequiredSetting(settings, "RecipientEmail");
            string username = GetRequiredSetting(settings, "Username");
            string password = GetRequiredSetting(settings, "Password");

            if (!int.TryParse(settings["Port"], out int port))
            {
                throw new InvalidOperationException(
                    "Email SMTP Port is missing or invalid.");
            }

            var emailMessage = new MimeMessage();

            emailMessage.From.Add(new MailboxAddress(senderName, senderEmail));

            emailMessage.To.Add(MailboxAddress.Parse(recipientEmail));

            emailMessage.ReplyTo.Add(MailboxAddress.Parse(email));

            emailMessage.Subject = $"Contact Enquiry: {subject}";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <h2>New Contact Enquiry - Nails By Lani</h2>

                    <p><strong>Name:</strong>
                    {System.Net.WebUtility.HtmlEncode(fullName)}</p>

                    <p><strong>Email:</strong>
                    {System.Net.WebUtility.HtmlEncode(email)}</p>

                    <p><strong>Phone:</strong>
                    {System.Net.WebUtility.HtmlEncode(phone)}</p>

                    <p><strong>Subject:</strong>
                    {System.Net.WebUtility.HtmlEncode(subject)}</p>

                    <p><strong>Message:</strong></p>

                    <p>{System.Net.WebUtility.HtmlEncode(message)
                        .Replace("\n", "<br>")}</p>
                "
            };

            emailMessage.Body = bodyBuilder.ToMessageBody();

            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            await smtp.ConnectAsync(smtpServer,port,SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(username, password);

            await smtp.SendAsync(emailMessage);

            await smtp.DisconnectAsync(true);
        }

        public async Task SendAppointmentConfirmationAsync(string fullName,string customerEmail,DateOnly appointmentDate,TimeOnly startTime,TimeOnly endTime,IEnumerable<(string ServiceName, decimal Price)> services)
        {
            var settings = _configuration.GetSection("EmailSettings");

            string smtpServer = GetRequiredSetting(settings, "SmtpServer");
            string senderName = GetRequiredSetting(settings, "SenderName");
            string senderEmail = GetRequiredSetting(settings, "SenderEmail");
            string username = GetRequiredSetting(settings, "Username");
            string password = GetRequiredSetting(settings, "Password");

            if (!int.TryParse(settings["Port"], out int port))
            {
                throw new InvalidOperationException(
                    "Email SMTP Port is missing or invalid.");
            }

            var selectedServices = services.ToList();
            decimal totalAmount = selectedServices.Sum(x => x.Price);

            string safeName = System.Net.WebUtility.HtmlEncode(fullName);

            string serviceRows = string.Join("", selectedServices.Select(service => $@"
                <tr>
                    <td style='padding:12px; border-bottom:1px solid #eee;'>
                        {System.Net.WebUtility.HtmlEncode(service.ServiceName)}
                    </td>
                    <td style='padding:12px; border-bottom:1px solid #eee; text-align:right;'>
                        R{service.Price:N2}
                    </td>
                </tr>
            "));

            var emailMessage = new MimeMessage();

            emailMessage.From.Add(
                new MailboxAddress(senderName, senderEmail));

            emailMessage.To.Add(
                MailboxAddress.Parse(customerEmail));

            emailMessage.Subject = "Your Appointment Confirmation - Nails By Lani";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                <div style='font-family: Arial, sans-serif; background-color:#fdf8fa; padding:30px;'>

                    <div style='max-width:600px; margin:auto; background:white;
                                border-radius:12px; overflow:hidden;'>

                        <div style='background-color:#bd788b; color:white;
                                    padding:25px; text-align:center;'>

                            <h1 style='margin:0; font-family:Georgia,serif;'>
                                Nails By Lani
                            </h1>

                            <p style='margin-bottom:0;'>
                                Your Nails, Your Style, Your Statement
                            </p>

                        </div>

                        <div style='padding:30px;'>

                            <h2 style='color:#473238;'>
                                Your appointment is confirmed!
                            </h2>

                            <p>Dear {safeName},</p>

                            <p>
                                Thank you for choosing Nails By Lani.
                                Your appointment has been successfully booked.
                                We look forward to seeing you!
                            </p>

                            <h3 style='color:#473238;'>Appointment Details</h3>

                            <table style='width:100%; border-collapse:collapse;'>
                                <tr>
                                    <td style='padding:8px 0;'><strong>Date:</strong></td>
                                    <td>{appointmentDate.ToString("dddd, dd MMMM yyyy")}</td>
                                </tr>

                                <tr>
                                    <td style='padding:8px 0;'><strong>Start time:</strong></td>
                                    <td>{startTime:HH:mm}</td>
                                </tr>

                                <tr>
                                    <td style='padding:8px 0;'><strong>End time:</strong></td>
                                    <td>{endTime:HH:mm}</td>
                                </tr>

                                <tr>
                                    <td style='padding:8px 0;'><strong>Status:</strong></td>
                                    <td>Confirmed</td>
                                </tr>
                            </table>

                            <h3 style='color:#473238;'>Selected Services</h3>

                            <table style='width:100%; border-collapse:collapse;'>
                                <thead>
                                    <tr style='background-color:#fdf1f4;'>
                                        <th style='padding:12px; text-align:left;'>Service</th>
                                        <th style='padding:12px; text-align:right;'>Price</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    {serviceRows}
                                </tbody>

                                <tfoot>
                                    <tr>
                                        <td style='padding:15px 12px;'>
                                            <strong>Total Amount</strong>
                                        </td>
                                        <td style='padding:15px 12px; text-align:right;
                                                   color:#bd788b;'>
                                            <strong>R{totalAmount:N2}</strong>
                                        </td>
                                    </tr>
                                </tfoot>
                            </table>

                            <p style='margin-top:25px;'>
                                If you have any questions, please contact us.
                            </p>

                            <p>
                                Kind regards,<br/>
                                <strong>Nails By Lani</strong>
                            </p>

                        </div>

                        <div style='background-color:#fdf1f4; padding:15px;
                                    text-align:center; color:#777; font-size:12px;'>

                            Thank you for booking with Nails By Lani.

                        </div>

                    </div>
                </div>"
                    };

            emailMessage.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(smtpServer,port,SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(username, password);

            await smtp.SendAsync(emailMessage);

            await smtp.DisconnectAsync(true);
        }
        public async Task SendPasswordResetEmailAsync(string customerEmail,string customerName,string resetLink)
        {
            var settings = _configuration.GetSection("EmailSettings");

            string smtpServer = GetRequiredSetting(settings, "SmtpServer");
            string senderName = GetRequiredSetting(settings, "SenderName");
            string senderEmail = GetRequiredSetting(settings, "SenderEmail");
            string username = GetRequiredSetting(settings, "Username");
            string password = GetRequiredSetting(settings, "Password");

            if (!int.TryParse(settings["Port"], out int port))
            {
                throw new InvalidOperationException(
                    "Email SMTP Port is missing or invalid.");
            }

            string safeName = System.Net.WebUtility.HtmlEncode(customerName);
            string safeLink = System.Net.WebUtility.HtmlEncode(resetLink);

            var emailMessage = new MimeMessage();

            emailMessage.From.Add(
                new MailboxAddress(senderName, senderEmail));

            emailMessage.To.Add(
                MailboxAddress.Parse(customerEmail));

            emailMessage.Subject = "Reset Your Password - Nails By Lani";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <div style='font-family:Arial,sans-serif;
                                background-color:#fdf8fa;padding:30px;'>

                        <div style='max-width:600px;margin:auto;
                                    background:white;border-radius:12px;
                                    overflow:hidden;'>

                            <div style='background-color:#bd788b;
                                        color:white;padding:25px;text-align:center;'>
                                <h1 style='font-family:Georgia,serif;'>
                                    Nails By Lani
                                </h1>
                            </div>

                            <div style='padding:30px;color:#473238;'>
                                <h2>Password Reset Request</h2>

                                <p>Hello {safeName},</p>

                                <p>
                                    We received a request to reset your
                                    Nails By Lani account password.
                                </p>

                                <p>
                                    Click the button below to create a new password.
                                    This link will expire in 30 minutes.
                                </p>

                                <div style='text-align:center;margin:30px 0;'>
                                    <a href='{safeLink}'
                                       style='background-color:#bd788b;
                                              color:white;padding:14px 25px;
                                              text-decoration:none;
                                              border-radius:6px;display:inline-block;'>
                                        Reset Password
                                    </a>
                                </div>

                                <p>
                                    If you did not request a password reset,
                                    you can safely ignore this email.
                                </p>

                                <p>
                                    Kind regards,<br/>
                                    <strong>Nails By Lani</strong>
                                </p>
                            </div>
                        </div>
                    </div>"
                        };

            emailMessage.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                smtpServer, port, SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(username, password);

            await smtp.SendAsync(emailMessage);

            await smtp.DisconnectAsync(true);
        }

        private static string GetRequiredSetting(IConfigurationSection settings,string key)
        {
            string? value = settings[key];

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"Email configuration '{key}' is missing.");
            }

            return value;
        }
    }
}


