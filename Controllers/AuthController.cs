using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MultiTenant.Context;
using MultiTenant.DTOs;
using MultiTenant.Entities.MainDbEntities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MultiTenant.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        ApplicationDbContext context,
        IConfiguration configuration,
        ILogger<AuthController> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Register(RegisterDto dto)
    {
        try
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                return BadRequest(ApiResponse<LoginResponse>.ErrorResponse(
                    "A user with this email already exists"));
            }

            var user = new AppUser
            {
                Email = dto.Email,
                Password = HashPassword(dto.Password),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Role = "User"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user, new List<CompanyDto>());

            var response = new LoginResponse(
                token,
                user.Email,
                user.FullName,
                user.Role,
                new List<CompanyDto>()
            );

            return Ok(ApiResponse<LoginResponse>.SuccessResponse(
                response,
                "User registered successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user");
            return StatusCode(500, ApiResponse<LoginResponse>.ErrorResponse(
                "An error occurred while registering the user"));
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(LoginDto dto)
    {
        try
        {
            var user = await _context.Users
                .Include(u => u.AppUserCompanies)
                    .ThenInclude(uc => uc.Company)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !VerifyPassword(dto.Password, user.Password))
            {
                return Unauthorized(ApiResponse<LoginResponse>.ErrorResponse(
                    "Invalid email or password"));
            }

            var companies = user.AppUserCompanies
                .Where(uc => uc.Company.IsActive)
                .Select(uc => new CompanyDto(
                    uc.Company.Id,
                    uc.Company.Name,
                    uc.Company.FullAddress,
                    uc.Company.TaxNumber,
                    uc.Company.IsActive,
                    uc.Company.CreatedAt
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

            return Ok(ApiResponse<LoginResponse>.SuccessResponse(
                response,
                "Login successful"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging in");
            return StatusCode(500, ApiResponse<LoginResponse>.ErrorResponse(
                "An error occurred while logging in"));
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

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    private bool VerifyPassword(string password, string hash)
    {
        var computedHash = HashPassword(password);
        return computedHash == hash;
    }
}