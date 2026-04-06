namespace Altamira.Identity.Core.Entities;

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string? EntraTenantId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime ProvisionedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AppUser> Users { get; set; } = new List<AppUser>();
}
