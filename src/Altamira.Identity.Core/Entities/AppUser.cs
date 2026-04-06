namespace Altamira.Identity.Core.Entities;

public class AppUser
{
    public Guid Id { get; set; }
    public string EntraObjectId { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string DisplayName { get; set; } = default!;
    public Guid TenantId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    public Tenant Tenant { get; set; } = default!;
    public ICollection<UserRole> Roles { get; set; } = new List<UserRole>();
}
