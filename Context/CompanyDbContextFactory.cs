using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MultiTenant.Context
{
    public class CompanyDbContextFactory : IDesignTimeDbContextFactory<CompanyDbContext>
    {
        public CompanyDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<CompanyDbContext>();
            //optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=TenantTemplate;Integrated Security=True;Trust Server Certificate=True;");
            optionsBuilder.UseSqlServer("Server=localhost;Database=TenantTemplate;Trusted_Connection=True;Encrypt=True;MultipleActiveResultSets=True;TrustServerCertificate=True;");
            return new CompanyDbContext(optionsBuilder.Options);
        }
    }
}
