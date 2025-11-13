namespace MultiTenant.Entities.MainDbEntities
{
    public sealed class AppUserCompany
    {
        public Guid UserId { get; set; }
        public AppUser User { get; set; } = null!;
        public Guid CompanyId { get; set; }
        public Company Company { get; set; } = null!;
        public bool IsDefault { get; set; } = false;
    }


}
