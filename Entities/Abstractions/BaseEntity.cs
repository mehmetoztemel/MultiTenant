using System.ComponentModel.DataAnnotations;

namespace MultiTenant.Entities.Abstractions
{
    public abstract class BaseEntity<TId>
    {

        [Key]
        public virtual TId Id { get; set; } = default!;
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
