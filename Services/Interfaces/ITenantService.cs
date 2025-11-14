using MultiTenant.Entities.MainDbEntities;

namespace MultiTenant.Services.Interfaces
{
    public interface ITenantService
    {
        string? GetCurrentTenantId();
        Company? GetCurrentTenant();
    }
}
