using AuditFlow.Application.Notes;

namespace AuditFlow.Infrastructure.Notes;

public sealed class InMemoryAuditAccessService : IAuditAccessService
{
    private readonly IReadOnlyDictionary<string, HashSet<Guid>> _permissions =
        new Dictionary<string, HashSet<Guid>>(StringComparer.OrdinalIgnoreCase)
        {
            ["alice"] = new HashSet<Guid> { DemoIds.AccessibleAudit },
            ["admin"] = new HashSet<Guid> { DemoIds.AccessibleAudit, DemoIds.RestrictedAudit }
        };

    public Task<bool> CanAccessAsync(string userId, Guid auditId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var allowed = _permissions.TryGetValue(userId, out var audits) && audits.Contains(auditId);
        return Task.FromResult(allowed);
    }
}
