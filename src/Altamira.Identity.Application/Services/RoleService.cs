using Altamira.Identity.Application.Exceptions;
using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;

namespace Altamira.Identity.Application.Services;

public class RoleService(
    IUserRepository userRepo,
    ICurrentUserContext currentUser,
    IAuditLogger audit)
{
    public async Task AssignRoleAsync(Guid userId, RoleType role, CancellationToken ct = default)
    {
        var target = await userRepo.GetByIdAsync(userId, ct)
            ?? throw new UserNotFoundException(userId);

        ValidatePermission(target.TenantId, role);

        if (target.Roles.Any(r => r.Role == role))
            return; // idempotent

        target.Roles.Add(new UserRole
        {
            UserId = userId,
            Role = role,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = currentUser.UserId
        });

        await userRepo.SaveChangesAsync(ct);
        await audit.LogAsync("RoleAssigned", userId, target.TenantId,
            $"Role {role} assigned by {currentUser.Email}", ct: ct);
    }

    public async Task RevokeRoleAsync(Guid userId, RoleType role, CancellationToken ct = default)
    {
        var target = await userRepo.GetByIdAsync(userId, ct)
            ?? throw new UserNotFoundException(userId);

        ValidatePermission(target.TenantId, role);

        var existing = target.Roles.FirstOrDefault(r => r.Role == role);
        if (existing is null)
            return; // idempotent

        target.Roles.Remove(existing);
        await userRepo.SaveChangesAsync(ct);
        await audit.LogAsync("RoleRevoked", userId, target.TenantId,
            $"Role {role} revoked by {currentUser.Email}", ct: ct);
    }

    private void ValidatePermission(Guid targetTenantId, RoleType role)
    {
        if (currentUser.IsSuperAdmin)
            return;

        if (!currentUser.HasRole(RoleType.TenantAdmin))
            throw new ForbiddenException("Only TenantAdmin or SuperAdmin can manage roles.");

        if (currentUser.TenantId != targetTenantId)
            throw new ForbiddenException("Cannot manage roles in another tenant.");

        if (role != RoleType.User)
            throw new ForbiddenException("TenantAdmin can only assign/revoke the User role.");
    }
}
