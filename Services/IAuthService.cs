using NailBookingAndGalleryManagementSystemAPI.DTO;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO request);

        Task<AuthResponseDTO> LoginAsync(LoginDTO request);
        Task ForgotPasswordAsync(ForgotPasswordDTO request);

        Task ResetPasswordAsync(ResetPasswordDTO request);
    }
}
