using System.ComponentModel.DataAnnotations;

namespace MultiTenant.Entities.Abstractions
{
    public abstract class BaseEntity<TId> : IAuditEntity
    {

        [Key]
        public virtual TId Id { get; set; } = default!;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
