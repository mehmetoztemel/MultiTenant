using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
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
        public DbSet<AppUser> Users { get; set; }
        public DbSet<AppUserCompany> AppUserCompanies { get; set; }


        //protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        //{
        //    // Ulid tipini string'e dönüştürmek için global converter
        //    configurationBuilder.Properties<Ulid>()
        //        .HaveConversion<UlidToStringConverter>();
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            // AppUserCompany (Kullanıcı-Şirket İlişkisi) entity konfigürasyonu
            // Bu tablo, çoktan çoğa (many-to-many) ilişki için ara tablodur
            modelBuilder.Entity<AppUserCompany>(entity =>
            {
                // Birleşik primary key (UserId ve CompanyId birlikte benzersiz olmalı)
                entity.HasKey(e => new { e.UserId, e.CompanyId });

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



    }


    // Migration işlemleri için tasarım zamanı DbContext factory'si
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            // Ana veritabanı bağlantı dizesi
            optionsBuilder.UseSqlServer("Server=MEHMET; Database=MainDb; User Id=sa; Password=sa.2016;MultipleActiveResultSets=True;TrustServerCertificate=true;");
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }

    // Ulid'den String'e dönüşüm için ValueConverter
    public class UlidToStringConverter : ValueConverter<Ulid, string>
    {
        public UlidToStringConverter() : base(
            ulid => ulid.ToString(),
            str => Ulid.Parse(str))
        {
        }
    }
}
