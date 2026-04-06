namespace Altamira.Identity.Application.DTOs;

public record TenantDto(Guid Id, string Name, string Slug, bool IsActive, DateTime ProvisionedAt);
