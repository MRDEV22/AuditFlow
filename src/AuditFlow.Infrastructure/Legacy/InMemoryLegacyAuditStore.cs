using AuditFlow.Application.Legacy;
using AuditFlow.Domain.Legacy;

namespace AuditFlow.Infrastructure.Legacy;

public sealed class InMemoryLegacyAuditStore : ILegacyAuditStore
{
    public Task<LegacyAudit?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        LegacyAudit? audit = id == DemoIds.LegacyAudit
            ? new LegacyAudit(id, "Vendor access audit", "owner@example.test")
            : null;
        return Task.FromResult(audit);
    }
}
