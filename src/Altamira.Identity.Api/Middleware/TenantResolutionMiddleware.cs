using Altamira.Identity.Core.Interfaces;

namespace Altamira.Identity.Api.Middleware;

public class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ITenantRepository tenantRepo)
    {
        string? slug = null;

        // 1. Request header
        if (context.Request.Headers.TryGetValue("X-Tenant-Slug", out var headerSlug))
        {
            slug = headerSlug.ToString();
        }
        // 2. Subdomain
        else if (context.Request.Host.Host.Contains('.'))
        {
            slug = context.Request.Host.Host.Split('.')[0];
        }
        // 3. JWT claim
        else
        {
            slug = context.User?.FindFirst("tenant_slug")?.Value;
        }

        if (!string.IsNullOrWhiteSpace(slug))
        {
            var tenant = await tenantRepo.GetBySlugAsync(slug, context.RequestAborted);
            if (tenant is not null)
            {
                context.Items["TenantId"] = tenant.Id;
            }
        }

        await next(context);
    }
}
