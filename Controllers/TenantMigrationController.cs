using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenant.Services.Interfaces;

namespace MultiTenant.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class TenantMigrationController : ControllerBase
{
    private readonly ITenantMigrationService _migrationService;

    public TenantMigrationController(ITenantMigrationService migrationService)
    {
        _migrationService = migrationService;
    }

    [HttpPost("migrate/{companyId}")]
    public async Task<IActionResult> MigrateCompany(Guid companyId)
    {
        var result = await _migrationService.MigrateCompanyAsync(companyId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("migrate-all")]
    public async Task<IActionResult> MigrateAllCompanies()
    {
        var results = await _migrationService.MigrateAllCompaniesAsync();
        return Ok(results);
    }

    [HttpGet("pending/{companyId}")]
    public async Task<IActionResult> GetPendingMigrations(Guid companyId)
    {
        var migrations = await _migrationService.GetPendingMigrationsAsync(companyId);
        return Ok(migrations);
    }

    [HttpGet("check-connection/{companyId}")]
    public async Task<IActionResult> CheckConnection(Guid companyId)
    {
        var isConnected = await _migrationService.CheckConnectionAsync(companyId);
        return Ok(new { isConnected });
    }
}