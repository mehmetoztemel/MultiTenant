using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MultiTenant.Entities.Abstractions;
using MultiTenant.Entities.CompanyDbEntities;
using MultiTenant.Entities.MainDbEntities;
using MultiTenant.Services.Interfaces;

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

        //public CompanyDbContext(ITenantService tenantService)
        //{
        //    var company = tenantService.GetCurrentTenant();
        //    if (company != null)
        //    {
        //        CreateConnectionStringWithCompany(company);
        //    }
        //}

        public CompanyDbContext(ITenantService tenantService)
        {
            var company = tenantService.CurrentTenant;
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

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<IAuditEntity>();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.Now;

                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.Now;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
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
}
