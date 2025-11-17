using Microsoft.EntityFrameworkCore;
using MultiTenant.Context;
using MultiTenant.Entities.MainDbEntities;
using MultiTenant.Services.Interfaces;

namespace MultiTenant.Services
{
    //public class TenantService : ITenantService
    //{
    //    private readonly IHttpContextAccessor _httpContextAccessor;
    //    private readonly ApplicationDbContext _context;
    //    private Company? _currentTenant;

    //    public TenantService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
    //    {
    //        _httpContextAccessor = httpContextAccessor;
    //        _context = context;
    //    }

    //    public string? GetCurrentTenantId()
    //    {
    //        if (_httpContextAccessor.HttpContext == null)
    //            return null;

    //        var companyId = _httpContextAccessor.HttpContext.Request
    //            .Headers["X-Company-Id"].FirstOrDefault();

    //        if (string.IsNullOrEmpty(companyId))
    //        {
    //            companyId = _httpContextAccessor.HttpContext.Items["CompanyId"]?.ToString();
    //        }

    //        return companyId;
    //    }

    //    public Company? GetCurrentTenant()
    //    {
    //        if (_currentTenant != null)
    //            return _currentTenant;

    //        var tenantId = GetCurrentTenantId();
    //        if (string.IsNullOrEmpty(tenantId))
    //            return null;

    //        _currentTenant = _context.Companies
    //            .AsNoTracking()
    //            .FirstOrDefault(c => c.Id == Guid.Parse(tenantId) && c.IsActive);

    //        return _currentTenant;
    //    }
    //}

    public class TenantService : ITenantService
    {
        private readonly ApplicationDbContext _context;
        private Company? _currentTenant;

        public Company? CurrentTenant => _currentTenant;

        public TenantService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void SetTenant(string tenantId)
        {
            if (string.IsNullOrEmpty(tenantId))
            {
                _currentTenant = null;
                return;
            }

            if (!Guid.TryParse(tenantId, out var guidTenantId))
            {
                _currentTenant = null;
                return;
            }

            _currentTenant = _context.Companies
                .AsNoTracking()
                .FirstOrDefault(c => c.Id == guidTenantId && c.IsActive);
        }
    }
}
