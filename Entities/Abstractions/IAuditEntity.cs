namespace MultiTenant.Entities.Abstractions
{
    public interface IAuditEntity
    {
        DateTime CreatedAt { get; set; }
        DateTime? UpdatedAt { get; set; }
    }
}
