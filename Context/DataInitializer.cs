using MultiTenant.Entities.MainDbEntities;
using MultiTenant.Utilities;

namespace MultiTenant.Context
{
    public static class DataInitializer
    {
        public static void Initialize(WebApplication app)
        {
            using (var scoped = app.Services.CreateScope())
            {
                var dbContext = scoped.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                if (!dbContext.AppUsers.Any(p => p.Email == "admin@admin.com"))
                {
                    AppUser user = new()
                    {
                        Email = "admin@admin.com",
                        Password = PasswordHelper.HashPassword("admin1234"),
                        FirstName = "System",
                        LastName = "Admin",
                        Role = "Admin"
                    };
                    dbContext.AppUsers.Add(user);
                    dbContext.SaveChanges();
                }
            }
        }
    }

}
