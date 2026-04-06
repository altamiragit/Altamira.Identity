using Altamira.Identity.Core.Entities;

namespace Altamira.Identity.Core.Interfaces;

public interface ICurrentUserContext
{
    Guid UserId { get; }
    Guid TenantId { get; }
    string Email { get; }
    string DisplayName { get; }
    IReadOnlyList<RoleType> Roles { get; }
    bool IsAuthenticated { get; }
    bool IsSuperAdmin { get; }
    bool HasRole(RoleType role);
}
