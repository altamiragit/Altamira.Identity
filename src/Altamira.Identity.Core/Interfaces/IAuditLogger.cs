namespace Altamira.Identity.Core.Interfaces;

public interface IAuditLogger
{
    Task LogAsync(string action, Guid? userId = null, Guid? tenantId = null,
                  string? detail = null, string? ip = null, CancellationToken ct = default);
}
