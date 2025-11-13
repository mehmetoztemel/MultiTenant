namespace MultiTenant.DTOs
{
    public record CreateCompanyDto(
    string Name,
    string FullAddress,
    string TaxDepartment,
    string TaxNumber,
    string Server,
    string DatabaseName,
    string? UserId,
    string? Password);
}
