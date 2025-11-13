using Microsoft.EntityFrameworkCore;
using MultiTenant.Context;
using MultiTenant.DTOs;
using MultiTenant.Entities.MainDbEntities;

namespace MultiTenant.Services
{
    public interface ICompanyService
    {
        Task<ApiResponse<CompanyDto>> CreateCompanyAsync(CreateCompanyDto dto);
        Task<ApiResponse<List<CompanyDto>>> GetAllCompaniesAsync();
        Task<ApiResponse<CompanyDto>> GetCompanyByIdAsync(Guid id);
        Task<ApiResponse<bool>> DeleteCompanyAsync(Guid id);
        Task<ApiResponse<bool>> AddCompanyUserAsync(CompanyUserDto dto);
    }

    public class CompanyService : ICompanyService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITenantMigrationService _migrationService;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(
            ApplicationDbContext context,
            ITenantMigrationService migrationService,
            ILogger<CompanyService> logger)
        {
            _context = context;
            _migrationService = migrationService;
            _logger = logger;
        }

        public async Task<ApiResponse<CompanyDto>> CreateCompanyAsync(CreateCompanyDto dto)
        {
            try
            {
                var exists = await _context.Companies
                    .AnyAsync(c => c.TaxNumber == dto.TaxNumber);

                if (exists)
                {
                    return ApiResponse<CompanyDto>.ErrorResponse(
                        "A company with this tax number already exists");
                }

                var company = new Company
                {
                    Name = dto.Name,
                    FullAddress = dto.FullAddress,
                    TaxNumber = dto.TaxNumber,
                    DatabaseName = dto.DatabaseName,
                    Server = dto.Server,
                    UserId = dto.UserId ?? string.Empty,
                    Password = dto.Password ?? string.Empty,
                };

                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                try
                {
                    using var tenantContext = new CompanyDbContext(company);
                    //await tenantContext.Database.EnsureCreatedAsync();
                    await tenantContext.Database.MigrateAsync();

                    _logger.LogInformation(
                        "Database created and migrated for company {CompanyId}",
                        company.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Database creation failed for company {CompanyId}", company.Id);

                    _context.Companies.Remove(company);
                    await _context.SaveChangesAsync();

                    return ApiResponse<CompanyDto>.ErrorResponse(
                        "Database creation failed",
                        new List<string> { ex.Message });
                }

                var companyDto = new CompanyDto(
                    company.Id,
                    company.Name,
                    company.FullAddress,
                    company.TaxNumber,
                    company.IsActive,
                    company.CreatedAt
                );

                return ApiResponse<CompanyDto>.SuccessResponse(
                    companyDto,
                    "Company created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating company");
                return ApiResponse<CompanyDto>.ErrorResponse(
                    "An error occurred while creating the company",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<List<CompanyDto>>> GetAllCompaniesAsync()
        {
            try
            {
                var companies = await _context.Companies
                    .OrderBy(c => c.Name)
                    .Select(c => new CompanyDto(
                        c.Id,
                        c.Name,
                        c.FullAddress,
                        c.TaxNumber,
                        c.IsActive,
                        c.CreatedAt
                    ))
                    .ToListAsync();

                return ApiResponse<List<CompanyDto>>.SuccessResponse(companies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting companies");
                return ApiResponse<List<CompanyDto>>.ErrorResponse(
                    "An error occurred while fetching companies");
            }
        }

        public async Task<ApiResponse<CompanyDto>> GetCompanyByIdAsync(Guid id)
        {
            try
            {
                var company = await _context.Companies
                    .Where(c => c.Id == id)
                    .Select(c => new CompanyDto(
                        c.Id,
                        c.Name,
                        c.FullAddress,
                        c.TaxNumber,
                        c.IsActive,
                        c.CreatedAt
                    ))
                    .FirstOrDefaultAsync();

                if (company == null)
                {
                    return ApiResponse<CompanyDto>.ErrorResponse("Company not found");
                }

                return ApiResponse<CompanyDto>.SuccessResponse(company);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting company {CompanyId}", id);
                return ApiResponse<CompanyDto>.ErrorResponse(
                    "An error occurred while fetching the company");
            }
        }

        public async Task<ApiResponse<bool>> DeleteCompanyAsync(Guid id)
        {
            try
            {
                var company = await _context.Companies.FindAsync(id);

                if (company == null)
                {
                    return ApiResponse<bool>.ErrorResponse("Company not found");
                }

                company.IsDeleted = true;
                company.UpdatedAt = DateTime.UtcNow;
                company.IsActive = false;

                await _context.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Company deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting company {CompanyId}", id);
                return ApiResponse<bool>.ErrorResponse(
                    "An error occurred while deleting the company");
            }
        }


        public async Task<ApiResponse<bool>> AddCompanyUserAsync(CompanyUserDto dto)
        {
            try
            {

                _context.AppUserCompanies.Add(new AppUserCompany
                {
                    CompanyId = dto.CompanyId,
                    UserId = dto.UserId
                });

                await _context.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Company user added successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding company user {CompanyId}", dto.CompanyId);
                return ApiResponse<bool>.ErrorResponse(
                    "An error occurred while adding the company user");
            }
        }
    }


    public record CompanyUserDto(Guid CompanyId, Guid UserId);
}
