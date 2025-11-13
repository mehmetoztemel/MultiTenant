using MultiTenant.Entities.Abstractions;

namespace MultiTenant.Entities.MainDbEntities
{
    public sealed class Company : BaseEntity<Guid>
    {
        public Company()
        {
            Id = Guid.NewGuid();
        }
        public string Name { get; set; } = string.Empty;
        public string FullAddress { get; set; } = string.Empty;
        public string TaxNumber { get; set; } = string.Empty;
        public string Server { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public ICollection<AppUserCompany> AppUserCompanies { get; set; } = new List<AppUserCompany>();
    }


}
