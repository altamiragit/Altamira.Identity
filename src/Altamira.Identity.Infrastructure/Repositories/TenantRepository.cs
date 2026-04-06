using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;
using Altamira.Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Altamira.Identity.Infrastructure.Repositories;

public class TenantRepository(IdentityDbContext db) : ITenantRepository
{
    public async Task<Tenant?> GetByIdAsync(Guid tenantId, CancellationToken ct = default)
        => await db.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId, ct);

    public async Task<Tenant?> GetBySlugAsync(string slug, CancellationToken ct = default)
        => await db.Tenants.FirstOrDefaultAsync(t => t.Slug == slug, ct);

    public async Task<IReadOnlyList<Tenant>> GetAllActiveAsync(CancellationToken ct = default)
        => await db.Tenants.Where(t => t.IsActive).ToListAsync(ct);

    public async Task AddAsync(Tenant tenant, CancellationToken ct = default)
        => await db.Tenants.AddAsync(tenant, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}
