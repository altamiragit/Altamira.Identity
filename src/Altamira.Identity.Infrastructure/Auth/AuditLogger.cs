using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;
using Altamira.Identity.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace Altamira.Identity.Infrastructure.Auth;

public class AuditLogger(IdentityDbContext db, ILogger<AuditLogger> logger) : IAuditLogger
{
    public async Task LogAsync(string action, Guid? userId = null, Guid? tenantId = null,
        string? detail = null, string? ip = null, CancellationToken ct = default)
    {
        try
        {
            db.AuditLogs.Add(new AuditLog
            {
                Id = Guid.NewGuid(),
                Action = action,
                UserId = userId,
                TenantId = tenantId,
                Detail = detail,
                IpAddress = ip,
                OccurredAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to write audit log for action {Action}", action);
        }
    }
}
