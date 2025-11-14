namespace MultiTenant.DTOs.Migrations
{
    public class MigrationResult
    {
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> AppliedMigrations { get; set; } = new List<string>();
        public DateTime MigratedAt { get; set; }
        public string? Error { get; set; }
    }
}
