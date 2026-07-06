using AuditFlow.Domain.Legacy;

namespace AuditFlow.Application.Legacy;

public interface ILegacyAuditStore
{
    Task<LegacyAudit?> GetAsync(Guid id, CancellationToken cancellationToken);
}
