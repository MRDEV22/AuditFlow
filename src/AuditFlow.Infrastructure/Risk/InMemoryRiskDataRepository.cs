using AuditFlow.Application.Risk;
using AuditFlow.Domain.Risk;

namespace AuditFlow.Infrastructure.Risk;

public sealed class InMemoryRiskDataRepository : IRiskDataRepository
{
    public Task<RiskData?> GetAsync(Guid auditId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        RiskData? data = auditId == DemoIds.RiskAudit
            ? new RiskData(auditId, Severity: 4, Likelihood: 3, HasRegulatoryImpact: true)
            : null;
        return Task.FromResult(data);
    }
}
