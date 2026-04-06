using Altamira.Identity.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Altamira.Identity.Application.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddIdentityApplication(this IServiceCollection services)
    {
        services.AddScoped<UserProvisioningService>();
        services.AddScoped<RoleService>();
        services.AddScoped<TenantProvisioningService>();
        services.AddScoped<UserQueryService>();
        return services;
    }
}
