using Altamira.Identity.Application.DTOs;
using Altamira.Identity.Application.Exceptions;
using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;

namespace Altamira.Identity.Application.Services;

public class TenantProvisioningService(
    ITenantRepository tenantRepo,
    ICurrentUserContext currentUser,
    IAuditLogger audit)
{
    public async Task<TenantDto> ProvisionAsync(string name, string slug, string? entraTenantId = null,
        CancellationToken ct = default)
    {
        if (!currentUser.IsSuperAdmin)
            throw new ForbiddenException("Only SuperAdmin can provision tenants.");

        var existing = await tenantRepo.GetBySlugAsync(slug, ct);
        if (existing is not null)
            throw new ConflictException($"Tenant with slug '{slug}' already exists.");

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = name,
            Slug = slug,
            EntraTenantId = entraTenantId,
            IsActive = true,
            ProvisionedAt = DateTime.UtcNow
        };

        await tenantRepo.AddAsync(tenant, ct);
        await tenantRepo.SaveChangesAsync(ct);

        await audit.LogAsync("TenantProvisioned", currentUser.UserId, tenant.Id,
            $"Tenant '{name}' ({slug}) provisioned", ct: ct);

        return new TenantDto(tenant.Id, tenant.Name, tenant.Slug, tenant.IsActive, tenant.ProvisionedAt);
    }
}
