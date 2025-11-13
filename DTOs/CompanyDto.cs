namespace MultiTenant.DTOs
{
    public record CompanyDto(
        Guid Id,
        string Name,
        string FullAddress,
        string TaxNumber,
        bool IsActive,
        DateTime CreatedAt);
}
