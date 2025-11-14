using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MultiTenant.Context;
using MultiTenant.DTOs;
using MultiTenant.DTOs.Auth;
using MultiTenant.DTOs.Companies;
using MultiTenant.Entities.MainDbEntities;
using MultiTenant.Services.Interfaces;
using MultiTenant.Utilities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MultiTenant.Services
{
    public class AuthService(IConfiguration _configuration, ILogger<AuthService> _logger,
                             ApplicationDbContext _context) : IAuthService
    {
        public async Task<ApiResponse<object>> RegisterAsync(RegisterDto dto)
        {
            try
            {
                if (await _context.AppUsers.AnyAsync(u => u.Email == dto.Email))
                {
                    return ApiResponse<object>.ErrorResponse("A user with this email already exists");
                }

                var user = new AppUser
                {
                    Email = dto.Email,
                    Password = PasswordHelper.HashPassword(dto.Password),
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Role = "User"
                };

                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync();

                return ApiResponse<object>.SuccessResponse(null, "User registered successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering user");
                return ApiResponse<object>.ErrorResponse("An error occurred while registering the user", new List<string> { ex.Message });
            }
        }
        public async Task<ApiResponse<LoginResponse>> Login(LoginDto dto)
        {
            try
            {
                var user = await _context.AppUsers
                    .Include(u => u.AppUserCompanies)
                        .ThenInclude(uc => uc.Company)
                    .FirstOrDefaultAsync(u => u.Email == dto.Email);

                if (user == null || !PasswordHelper.VerifyPassword(dto.Password, user.Password))
                {
                    return ApiResponse<LoginResponse>.ErrorResponse("Invalid email or password", null, 401);
                }

                var companies = user.AppUserCompanies
                    .Where(uc => uc.Company.IsActive)
                    .Select(uc => new CompanyDto(
                        uc.Company.Id,
                        uc.Company.Name,
                        uc.Company.FullAddress,
                        uc.Company.TaxNumber,
                        uc.Company.IsActive
                    ))
                    .ToList();

                var token = GenerateJwtToken(user, companies);

                var response = new LoginResponse(
                    token,
                    user.Email,
                    user.FullName,
                    user.Role,
                    companies
                );

                return ApiResponse<LoginResponse>.SuccessResponse(response, "Login successful");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging in");
                return ApiResponse<LoginResponse>.ErrorResponse("An error occurred while logging in", new List<string> { ex.Message }, 500);
            }
        }

        private string GenerateJwtToken(AppUser user, List<CompanyDto> companies)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role)
        };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryInMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
