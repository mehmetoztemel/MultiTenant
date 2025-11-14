using Microsoft.EntityFrameworkCore;
using MultiTenant.Entities.Abstractions;
using MultiTenant.Entities.MainDbEntities;

namespace MultiTenant.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<AppUserCompany> AppUserCompanies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // AppUser (Kullanıcı) entity konfigürasyonu
            modelBuilder.Entity<AppUser>(entity =>
            {
                // Email zorunlu ve maksimum 200 karakter
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
                // Email alanı benzersiz (unique) olmalı
                entity.HasIndex(e => e.Email).IsUnique();
                // Ad zorunlu ve maksimum 100 karakter
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                // Soyad zorunlu ve maksimum 100 karakter
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                // Silinmiş kayıtları sorgulardan otomatik olarak filtrele
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // Company (Şirket) entity konfigürasyonu
            modelBuilder.Entity<Company>(entity =>
            {
                // Şirket adı zorunlu ve maksimum 200 karakter
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                // Vergi numarası zorunlu ve maksimum 50 karakter
                entity.Property(e => e.TaxNumber).IsRequired().HasMaxLength(50);
                // Silinmiş kayıtları sorgulardan otomatik olarak filtrele
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // AppUserCompany (Kullanıcı-Şirket İlişkisi) entity konfigürasyonu
            // Bu tablo, çoktan çoğa (many-to-many) ilişki için ara tablodur
            modelBuilder.Entity<AppUserCompany>(entity =>
            {
                // Birleşik primary key (UserId ve CompanyId birlikte benzersiz olmalı)
                //entity.HasIndex(e => new { e.UserId, e.CompanyId }).IsUnique();

                // Kullanıcı ile ilişki: Bir kullanıcının birden fazla şirket kaydı olabilir
                entity.HasOne(e => e.User)
                    .WithMany(u => u.AppUserCompanies)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade); // Kullanıcı silindiğinde ilişkili kayıtlar da silinir

                // Şirket ile ilişki: Bir şirketin birden fazla kullanıcı kaydı olabilir
                entity.HasOne(e => e.Company)
                    .WithMany(c => c.AppUserCompanies)
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Cascade); // Şirket silindiğinde ilişkili kayıtlar da silinir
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


    }

}
