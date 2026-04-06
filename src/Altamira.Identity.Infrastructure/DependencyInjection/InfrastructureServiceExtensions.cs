using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;
using Altamira.Identity.Infrastructure.Auth;
using Altamira.Identity.Infrastructure.Data;
using Altamira.Identity.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Web;

namespace Altamira.Identity.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddIdentityInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<IdentityDbContext>(opts =>
            opts.UseSqlServer(configuration.GetConnectionString("IdentityDb")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IAuditLogger, AuditLogger>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserContext, HttpCurrentUserContext>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddMicrosoftIdentityWebApi(configuration.GetSection("AzureAd"));

        services.AddAuthorization(opts =>
        {
            opts.AddPolicy("SuperAdmin", p => p.RequireRole(RoleType.SuperAdmin.ToString()));
            opts.AddPolicy("TenantAdmin", p => p.RequireRole(
                RoleType.TenantAdmin.ToString(), RoleType.SuperAdmin.ToString()));
            opts.AddPolicy("AnyUser", p => p.RequireAuthenticatedUser());
            opts.AddPolicy("SameTenant", p => p.AddRequirements(new TenantRequirement()));
        });

        services.AddScoped<IAuthorizationHandler, TenantAuthorizationHandler>();

        return services;
    }
}
