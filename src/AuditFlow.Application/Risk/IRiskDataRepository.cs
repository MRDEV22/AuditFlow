using AuditFlow.Domain.Risk;

namespace AuditFlow.Application.Risk;

public interface IRiskDataRepository
{
    Task<RiskData?> GetAsync(Guid auditId, CancellationToken cancellationToken);
}
