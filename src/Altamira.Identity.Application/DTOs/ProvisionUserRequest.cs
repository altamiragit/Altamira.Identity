namespace Altamira.Identity.Application.DTOs;

public record ProvisionUserRequest(
    string EntraObjectId,
    string Email,
    string DisplayName,
    string? TenantSlug,
    string? EntraTenantId,
    string? IpAddress
);
