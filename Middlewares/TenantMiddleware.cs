namespace MultiTenant.Middlewares
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TenantMiddleware> _logger;

        public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? companyId = context.Request.Headers["X-Company-Id"].FirstOrDefault()
                             ?? context.Request.Query["companyId"].FirstOrDefault();

            if (!string.IsNullOrEmpty(companyId))
            {
                context.Items["CompanyId"] = companyId;
                _logger.LogInformation("Tenant context set: {CompanyId}", companyId);
            }

            await _next(context);
        }
    }
}
