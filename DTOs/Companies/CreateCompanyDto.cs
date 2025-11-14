namespace MultiTenant.DTOs.Companies
{
    public record CreateCompanyDto(
    string Name,
    string FullAddress,
    string TaxNumber,
    string Server,
    string DatabaseName,
    string? UserId,
    string? Password);
}
