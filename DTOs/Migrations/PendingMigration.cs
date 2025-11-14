namespace MultiTenant.DTOs.Migrations
{
    public class PendingMigration
    {
        public string MigrationId { get; set; } = string.Empty;
        public string MigrationName { get; set; } = string.Empty;
    }
}
