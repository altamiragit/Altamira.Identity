using Altamira.Identity.Core.Entities;

namespace Altamira.Identity.Application.DTOs;

public record UserDto(
    Guid Id,
    string Email,
    string DisplayName,
    Guid TenantId,
    string TenantName,
    IReadOnlyList<RoleType> Roles,
    DateTime? LastLoginAt
);
