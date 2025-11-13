using Microsoft.EntityFrameworkCore;
using MultiTenant.Context;
using MultiTenant.DTOs;
using MultiTenant.Entities.MainDbEntities;

namespace MultiTenant.Services
{
    public interface ITenantMigrationService
    {
        Task<MigrationResult> MigrateCompanyAsync(Guid companyId);
        Task<List<MigrationResult>> MigrateAllCompaniesAsync();
        Task<List<PendingMigration>> GetPendingMigrationsAsync(Guid companyId);
        Task<bool> CheckConnectionAsync(Guid companyId);
    }

    public class TenantMigrationService : ITenantMigrationService
    {
        private readonly ApplicationDbContext _mainContext;
        private readonly ILogger<TenantMigrationService> _logger;

        public TenantMigrationService(
            ApplicationDbContext mainContext,
            ILogger<TenantMigrationService> logger)
        {
            _mainContext = mainContext;
            _logger = logger;
        }

        public async Task<MigrationResult> MigrateCompanyAsync(Guid companyId)
        {
            var result = new MigrationResult
            {
                CompanyId = companyId,
                MigratedAt = DateTime.UtcNow
            };

            try
            {
                var company = await _mainContext.Companies
                    .FirstOrDefaultAsync(c => c.Id == companyId);

                if (company == null)
                {
                    result.Success = false;
                    result.Message = "Company not found";
                    return result;
                }

                result.CompanyName = company.Name;

                if (!await TestConnectionAsync(company))
                {
                    result.Success = false;
                    result.Message = "Database connection failed";
                    return result;
                }

                using var tenantContext = new CompanyDbContext(company);

                var pendingMigrations = await tenantContext.Database
                    .GetPendingMigrationsAsync();

                if (!pendingMigrations.Any())
                {
                    result.Success = true;
                    result.Message = "No pending migrations";
                    return result;
                }

                await tenantContext.Database.MigrateAsync();

                result.Success = true;
                result.AppliedMigrations = pendingMigrations.ToList();
                result.Message = $"Successfully applied {pendingMigrations.Count()} migration(s)";

                _logger.LogInformation(
                    "Migrations applied for company {CompanyId}: {Migrations}",
                    companyId,
                    string.Join(", ", result.AppliedMigrations));

                return result;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Error = ex.Message;
                result.Message = "Migration failed";

                _logger.LogError(ex, "Migration failed for company {CompanyId}", companyId);

                return result;
            }
        }

        public async Task<List<MigrationResult>> MigrateAllCompaniesAsync()
        {
            var companies = await _mainContext.Companies
                .Where(c => c.IsActive)
                .ToListAsync();
            var results = new List<MigrationResult>();

            foreach (var company in companies)
            {
                var result = await MigrateCompanyAsync(company.Id);
                results.Add(result);
            }

            return results;
        }

        public async Task<List<PendingMigration>> GetPendingMigrationsAsync(Guid companyId)
        {
            var company = await _mainContext.Companies
                .FirstOrDefaultAsync(c => c.Id == companyId);

            if (company == null)
                return new List<PendingMigration>();

            try
            {
                using var tenantContext = new CompanyDbContext(company);

                var pending = await tenantContext.Database
                    .GetPendingMigrationsAsync();

                return pending.Select(m => new PendingMigration
                {
                    MigrationId = m,
                    MigrationName = m
                }).ToList();
            }
            catch
            {
                return new List<PendingMigration>();
            }
        }

        public async Task<bool> CheckConnectionAsync(Guid companyId)
        {
            var company = await _mainContext.Companies
                .FirstOrDefaultAsync(c => c.Id == companyId);

            if (company == null)
                return false;

            return await TestConnectionAsync(company);
        }

        private async Task<bool> TestConnectionAsync(Company company)
        {
            try
            {
                using var tenantContext = new CompanyDbContext(company);
                return await tenantContext.Database.CanConnectAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Connection test failed for company {CompanyId}", company.Id);
                return false;
            }
        }
    }
}
