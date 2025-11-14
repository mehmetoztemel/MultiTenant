using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MultiTenant.Context
{
    // Migration işlemleri için tasarım zamanı DbContext factory'si
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            //optionsBuilder.UseSqlServer("Server=.....; Database=MainDb; User Id=..; Password=.....;MultipleActiveResultSets=True;TrustServerCertificate=true;");
            optionsBuilder.UseSqlServer("Server=localhost;Database=MainDb;Trusted_Connection=True;Encrypt=True;MultipleActiveResultSets=True;TrustServerCertificate=True;");
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }

}
