using System.Security.Claims;
using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Altamira.Identity.Infrastructure.Auth;

public class HttpCurrentUserContext(IHttpContextAccessor httpContextAccessor, IUserRepository userRepo) : ICurrentUserContext
{
    private AppUser? _cachedUser;
    private bool _loaded;

    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public Guid UserId => GetUser()?.Id ?? Guid.Empty;
    public Guid TenantId => GetUser()?.TenantId ?? Guid.Empty;
    public string Email => GetUser()?.Email ?? string.Empty;
    public string DisplayName => GetUser()?.DisplayName ?? string.Empty;

    public IReadOnlyList<RoleType> Roles =>
        GetUser()?.Roles.Select(r => r.Role).ToList().AsReadOnly()
        ?? (IReadOnlyList<RoleType>)Array.Empty<RoleType>();

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;
    public bool IsSuperAdmin => Roles.Contains(RoleType.SuperAdmin);

    public bool HasRole(RoleType role) => Roles.Contains(role);

    private AppUser? GetUser()
    {
        if (_loaded) return _cachedUser;
        _loaded = true;

        var oid = Principal?.FindFirstValue("oid")
                  ?? Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(oid)) return null;

        // Blocking call in sync context — acceptable for scoped per-request use
        _cachedUser = userRepo.GetByEntraObjectIdAsync(oid).GetAwaiter().GetResult();
        return _cachedUser;
    }
}
