using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Altamira.Identity.Infrastructure.Auth;

public class TenantRequirement : IAuthorizationRequirement;

public class TenantAuthorizationHandler(ICurrentUserContext currentUser, IHttpContextAccessor httpContextAccessor)
    : AuthorizationHandler<TenantRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, TenantRequirement requirement)
    {
        if (currentUser.IsSuperAdmin)
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var httpContext = httpContextAccessor.HttpContext;
        var routeTenantId = httpContext?.Request.RouteValues["tenantId"]?.ToString();

        if (routeTenantId is not null
            && Guid.TryParse(routeTenantId, out var tenantId)
            && tenantId == currentUser.TenantId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
