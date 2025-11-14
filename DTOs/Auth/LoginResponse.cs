using MultiTenant.DTOs.Companies;

namespace MultiTenant.DTOs.Auth
{
    public record LoginResponse(
        string Token,
        string Email,
        string FullName,
        string Role,
        List<CompanyDto> Companies);

}
