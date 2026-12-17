using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using NailBookingAndGalleryManagementSystemAPI.DTO;
using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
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
