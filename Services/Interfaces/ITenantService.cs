using MultiTenant.Entities.MainDbEntities;

namespace MultiTenant.Services.Interfaces
{
    //public interface ITenantService
    //{
    //    string? GetCurrentTenantId();
    //    Company? GetCurrentTenant();
    //}


    public interface ITenantService
    {
        Company? CurrentTenant { get; }
        void SetTenant(string tenantId);
    }
}
