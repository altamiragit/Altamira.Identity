using Altamira.Identity.Application.DTOs;
using Altamira.Identity.Application.Exceptions;
using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;

namespace Altamira.Identity.Application.Services;

public class UserProvisioningService(
    IUserRepository userRepo,
    ITenantRepository tenantRepo,
    IAuditLogger audit)
{
    public async Task<UserDto> ProvisionAsync(ProvisionUserRequest request, CancellationToken ct = default)
    {
        var existing = await userRepo.GetByEntraObjectIdAsync(request.EntraObjectId, ct);

        if (existing is not null)
        {
            existing.LastLoginAt = DateTime.UtcNow;
            await userRepo.SaveChangesAsync(ct);
            await audit.LogAsync("UserLogin", existing.Id, existing.TenantId,
                $"Returning user login: {existing.Email}", request.IpAddress, ct);
            return ToDto(existing);
        }

        // Resolve tenant
        Tenant? tenant = null;
        if (!string.IsNullOrWhiteSpace(request.TenantSlug))
        {
            tenant = await tenantRepo.GetBySlugAsync(request.TenantSlug, ct);
        }
        else if (!string.IsNullOrWhiteSpace(request.EntraTenantId))
        {
            var allTenants = await tenantRepo.GetAllActiveAsync(ct);
            tenant = allTenants.FirstOrDefault(t => t.EntraTenantId == request.EntraTenantId);
        }

        if (tenant is null)
            throw new TenantNotFoundException(request.TenantSlug ?? request.EntraTenantId ?? "no tenant specified");

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            EntraObjectId = request.EntraObjectId,
            Email = request.Email,
            DisplayName = request.DisplayName,
            TenantId = tenant.Id,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            LastLoginAt = DateTime.UtcNow,
            Tenant = tenant
        };

        user.Roles.Add(new UserRole
        {
            UserId = user.Id,
            Role = RoleType.User,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = user.Id
        });

        await userRepo.AddAsync(user, ct);
        await userRepo.SaveChangesAsync(ct);

        await audit.LogAsync("UserProvisioned", user.Id, tenant.Id,
            $"New user provisioned: {user.Email}", request.IpAddress, ct);

        return ToDto(user);
    }

    private static UserDto ToDto(AppUser user) => new(
        user.Id,
        user.Email,
        user.DisplayName,
        user.TenantId,
        user.Tenant?.Name ?? "",
        user.Roles.Select(r => r.Role).ToList().AsReadOnly(),
        user.LastLoginAt
    );
}
