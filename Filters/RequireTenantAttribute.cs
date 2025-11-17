using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MultiTenant.DTOs;
using MultiTenant.Services.Interfaces;

namespace MultiTenant.Filters
{
    public class RequireTenantAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var tenantService = context.HttpContext.RequestServices.GetRequiredService<ITenantService>();
            //var tenant = tenantService.GetCurrentTenant();

            var tenant = tenantService.CurrentTenant;

            if (tenant == null)
            {
                context.Result = new BadRequestObjectResult(
                    ApiResponse<object>.ErrorResponse("No tenant selected. Please provide X-Company-Id header"));
            }

            base.OnActionExecuting(context);
        }
    }
}
