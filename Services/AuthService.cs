using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NailBookingAndGalleryManagementSystemAPI.Data;
using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;
        private readonly NailDbContext _context;
        private readonly IEmailService _emailService;

        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher,
            IConfiguration configuration,
            NailDbContext context,
            IEmailService emailService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
            _context = context;
            _emailService = emailService;
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            // Check whether the email is already registered.
            var existingUser = await _userRepository.GetByEmailAsync(email);

            if (existingUser != null)
            {
                throw new InvalidOperationException("An account with this email address already exists.");
            }

            // Retrieve the Customer role.
            var customerRole = await _userRepository.GetRoleByNameAsync("Customer");

            if (customerRole == null)
            {
                throw new InvalidOperationException("The Customer role has not been configured.");
            }

            var user = new User
            {
                RoleID = customerRole.RoleID,
                FullName = request.FullName.Trim(),
                Email = email,
                Phone = request.Phone.Trim(),
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            // Hash the password before saving the user.
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password);

            // Save User and Customer records.
            await _userRepository.CreateUserAsync(user);

            // Return the registered user's authentication details.
            return new AuthResponseDTO
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                Role = customerRole.RoleName,
                Token = GenerateJwtToken(user, customerRole.RoleName)
            };
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            // Retrieve user by email.
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid email address or password.");
            }

            // Check whether the account is active.
            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException("This account is inactive. Please contact the administrator.");
            }

            // Verify the supplied password.
            var passwordResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Invalid email address or password.");
            }

            if (user.Role == null)
            {
                throw new InvalidOperationException("The user does not have an assigned role.");
            }

            string roleName = user.Role.RoleName;

            return new AuthResponseDTO
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                Role = roleName,
                Token = GenerateJwtToken(user, roleName)
            };
        }
        public async Task ForgotPasswordAsync(ForgotPasswordDTO request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetByEmailAsync(email);

            // Always return the same response, whether the email exists or not.
            if (user == null || !user.IsActive)
                return;

            // Invalidate previous unused reset tokens.
            var previousTokens = await _context.PasswordResetToken
                .Where(x => x.UserID == user.UserID && !x.IsUsed)
                .ToListAsync();

            foreach (var oldToken in previousTokens)
            {
                oldToken.IsUsed = true;
            }

            // Generate a cryptographically secure token.
            string token = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(32))
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");

            // Store only the SHA-256 hash.
            string tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token)));

            var resetToken = new PasswordResetToken
            {
                UserID = user.UserID,
                TokenHash = tokenHash,
                CreatedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddMinutes(30),
                IsUsed = false
            };

            await _context.PasswordResetToken.AddAsync(resetToken);
            await _context.SaveChangesAsync();

            string? frontendUrl = _configuration["AppSettings:FrontendUrl"];

            if (string.IsNullOrWhiteSpace(frontendUrl))
            {
                throw new InvalidOperationException(
                    "Frontend URL configuration is missing.");
            }

            string resetLink =
                $"{frontendUrl.TrimEnd('/')}/reset-password?token={Uri.EscapeDataString(token)}";

            await _emailService.SendPasswordResetEmailAsync(
                user.Email,
                user.FullName,
                resetLink);
        }
        public async Task ResetPasswordAsync(ResetPasswordDTO request)
        {
            string tokenHash = Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(request.Token)));

            var resetToken = await _context.PasswordResetToken
                .FirstOrDefaultAsync(x =>
                    x.TokenHash == tokenHash &&
                    !x.IsUsed &&
                    x.ExpiryDate > DateTime.UtcNow);

            if (resetToken == null)
            {
                throw new InvalidOperationException(
                    "This password reset link is invalid or has expired.");
            }

            var user = await _context.User
                .FirstOrDefaultAsync(x => x.UserID == resetToken.UserID);

            if (user == null || !user.IsActive)
            {
                throw new InvalidOperationException(
                    "Unable to reset this account's password.");
            }

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.NewPassword);

            // Mark the token as used.
            resetToken.IsUsed = true;

            // Invalidate any other outstanding reset tokens for this user.
            var otherTokens = await _context.PasswordResetToken
                .Where(x => x.UserID == user.UserID &&
                            x.TokenID != resetToken.TokenID &&
                            !x.IsUsed)
                .ToListAsync();

            foreach (var otherToken in otherTokens)
            {
                otherToken.IsUsed = true;
            }

            user.ModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
        private string GenerateJwtToken(User user, string roleName)
        {
            var jwtSettings = _configuration.GetSection("Jwt");

            string? secretKey = jwtSettings["Key"];
            string? issuer = jwtSettings["Issuer"];
            string? audience = jwtSettings["Audience"];

            if (string.IsNullOrWhiteSpace(secretKey) ||
                string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "JWT configuration is missing.");
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, roleName)
            };

            int expiryMinutes = int.TryParse(
                jwtSettings["ExpiryMinutes"], out int minutes)
                ? minutes
                : 60;

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
