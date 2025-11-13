using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MultiTenant.Entities.CompanyDbEntities;
using MultiTenant.Entities.MainDbEntities;
using MultiTenant.Services;

namespace MultiTenant.Context
{
    public sealed class CompanyDbContext : DbContext
    {
        private string connectionString = string.Empty;

        public CompanyDbContext(DbContextOptions<CompanyDbContext> options) : base(options)
        {
        }

        public CompanyDbContext(Company company)
        {
            CreateConnectionStringWithCompany(company);
        }

        public CompanyDbContext(ITenantService tenantService)
        {
            var company = tenantService.GetCurrentTenant();
            if (company != null)
            {
                CreateConnectionStringWithCompany(company);
            }
        }

        public DbSet<Product> Products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured && !string.IsNullOrEmpty(connectionString))
            {
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.HasQueryFilter(e => !e.IsDeleted);
            });
        }

        private void CreateConnectionStringWithCompany(Company company)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = company.Server,
                InitialCatalog = company.DatabaseName,
                ConnectTimeout = 30,
                Encrypt = true,
                TrustServerCertificate = true,
                ApplicationIntent = ApplicationIntent.ReadWrite,
                MultiSubnetFailover = false
            };

            if (string.IsNullOrEmpty(company.UserId))
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.IntegratedSecurity = false;
                builder.UserID = company.UserId;
                builder.Password = company.Password;
            }

            connectionString = builder.ConnectionString;
        }
    }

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
