namespace MultiTenant.DTOs.Companies
{
    public record CompanyDto(
        Guid Id,
        string Name,
        string FullAddress,
        string TaxNumber,
        bool IsActive);
}
