using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;
using Altamira.Identity.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Altamira.Identity.Infrastructure.Repositories;

public class UserRepository(IdentityDbContext db) : IUserRepository
{
    public async Task<AppUser?> GetByEntraObjectIdAsync(string entraObjectId, CancellationToken ct = default)
        => await db.Users
            .Include(u => u.Tenant)
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.EntraObjectId == entraObjectId, ct);

    public async Task<AppUser?> GetByIdAsync(Guid userId, CancellationToken ct = default)
        => await db.Users
            .Include(u => u.Tenant)
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);

    public async Task<IReadOnlyList<AppUser>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
        => await db.Users
            .Include(u => u.Tenant)
            .Include(u => u.Roles)
            .Where(u => u.TenantId == tenantId)
            .ToListAsync(ct);

    public async Task AddAsync(AppUser user, CancellationToken ct = default)
        => await db.Users.AddAsync(user, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}
