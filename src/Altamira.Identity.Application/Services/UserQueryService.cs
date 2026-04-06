using Altamira.Identity.Application.DTOs;
using Altamira.Identity.Application.Exceptions;
using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;

namespace Altamira.Identity.Application.Services;

public class UserQueryService(
    IUserRepository userRepo,
    ICurrentUserContext currentUser)
{
    public async Task<UserDto> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var user = await userRepo.GetByIdAsync(currentUser.UserId, ct)
            ?? throw new UserNotFoundException(currentUser.UserId);
        return ToDto(user);
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        var users = await userRepo.GetByTenantAsync(tenantId, ct);
        return users.Select(ToDto).ToList().AsReadOnly();
    }

    public async Task<bool> ValidateTenantAccessAsync(Guid userId, Guid tenantId, CancellationToken ct = default)
    {
        var user = await userRepo.GetByIdAsync(userId, ct);
        if (user is null) return false;
        return user.TenantId == tenantId;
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
