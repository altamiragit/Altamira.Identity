using Altamira.Identity.Core.Entities;

namespace Altamira.Identity.Core.Interfaces;

public interface IUserRepository
{
    Task<AppUser?> GetByEntraObjectIdAsync(string entraObjectId, CancellationToken ct = default);
    Task<AppUser?> GetByIdAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);
    Task AddAsync(AppUser user, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
