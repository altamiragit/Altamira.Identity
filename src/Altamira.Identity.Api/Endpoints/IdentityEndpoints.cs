using Altamira.Identity.Application.DTOs;
using Altamira.Identity.Application.Services;
using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;

namespace Altamira.Identity.Api.Endpoints;

public static class IdentityEndpoints
{
    public static void MapIdentityEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/identity");

        group.MapPost("/provision", async (
            ProvisionUserRequest request,
            UserProvisioningService provisioning,
            HttpContext context,
            CancellationToken ct) =>
        {
            var enriched = request with { IpAddress = context.Connection.RemoteIpAddress?.ToString() };
            var user = await provisioning.ProvisionAsync(enriched, ct);
            return Results.Ok(user);
        }).RequireAuthorization("AnyUser");

        group.MapGet("/me", async (
            UserQueryService query,
            CancellationToken ct) =>
        {
            var user = await query.GetCurrentUserAsync(ct);
            return Results.Ok(user);
        }).RequireAuthorization("AnyUser");

        group.MapGet("/tenants/{tenantId:guid}/users", async (
            Guid tenantId,
            UserQueryService query,
            CancellationToken ct) =>
        {
            var users = await query.GetUsersByTenantAsync(tenantId, ct);
            return Results.Ok(users);
        }).RequireAuthorization("TenantAdmin").RequireAuthorization("SameTenant");

        group.MapPost("/tenants/{tenantId:guid}/users/{userId:guid}/roles", async (
            Guid tenantId,
            Guid userId,
            RoleAssignRequest request,
            RoleService roleService,
            CancellationToken ct) =>
        {
            var role = Enum.Parse<RoleType>(request.Role, ignoreCase: true);
            await roleService.AssignRoleAsync(userId, role, ct);
            return Results.Ok();
        }).RequireAuthorization("TenantAdmin").RequireAuthorization("SameTenant");

        group.MapDelete("/tenants/{tenantId:guid}/users/{userId:guid}/roles/{role}", async (
            Guid tenantId,
            Guid userId,
            string role,
            RoleService roleService,
            CancellationToken ct) =>
        {
            var roleType = Enum.Parse<RoleType>(role, ignoreCase: true);
            await roleService.RevokeRoleAsync(userId, roleType, ct);
            return Results.Ok();
        }).RequireAuthorization("TenantAdmin").RequireAuthorization("SameTenant");

        group.MapPost("/tenants", async (
            TenantCreateRequest request,
            TenantProvisioningService tenantService,
            CancellationToken ct) =>
        {
            var tenant = await tenantService.ProvisionAsync(request.Name, request.Slug, request.EntraTenantId, ct);
            return Results.Created($"/api/identity/tenants/{tenant.Id}", tenant);
        }).RequireAuthorization("SuperAdmin");

        group.MapGet("/tenants", async (
            TenantProvisioningService tenantService,
            Core.Interfaces.ITenantRepository tenantRepo,
            CancellationToken ct) =>
        {
            var tenants = await tenantRepo.GetAllActiveAsync(ct);
            var dtos = tenants.Select(t => new TenantDto(t.Id, t.Name, t.Slug, t.IsActive, t.ProvisionedAt)).ToList();
            return Results.Ok(dtos);
        }).RequireAuthorization("SuperAdmin");
    }
}

public record RoleAssignRequest(string Role);
public record TenantCreateRequest(string Name, string Slug, string? EntraTenantId);
