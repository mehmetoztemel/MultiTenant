using MultiTenant.Entities.Abstractions;

namespace MultiTenant.Entities.MainDbEntities
{
    public class AppUser : BaseEntity<Guid>
    {
        public AppUser()
        {
            Id = Guid.NewGuid();
        }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string Role { get; set; } = string.Empty;
        public ICollection<AppUserCompany> AppUserCompanies { get; set; } = new List<AppUserCompany>();
    }
}
