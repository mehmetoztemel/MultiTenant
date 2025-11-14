using MultiTenant.DTOs.Migrations;

namespace MultiTenant.Services.Interfaces
{
    public interface ITenantMigrationService
    {
        Task<MigrationResult> MigrateCompanyAsync(Guid companyId);
        Task<List<MigrationResult>> MigrateAllCompaniesAsync();
        Task<List<PendingMigration>> GetPendingMigrationsAsync(Guid companyId);
        Task<bool> CheckConnectionAsync(Guid companyId);
    }
}
