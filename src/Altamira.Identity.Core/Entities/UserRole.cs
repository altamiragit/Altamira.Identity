namespace Altamira.Identity.Core.Entities;

public class UserRole
{
    public Guid UserId { get; set; }
    public RoleType Role { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public Guid AssignedBy { get; set; }

    public AppUser User { get; set; } = default!;
}

public enum RoleType
{
    SuperAdmin = 0,
    TenantAdmin = 1,
    User = 2
}
