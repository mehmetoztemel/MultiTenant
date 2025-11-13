namespace MultiTenant.DTOs
{
    public record LoginResponse(
        string Token,
        string Email,
        string FullName,
        string Role,
        List<CompanyDto> Companies);
}
