using AuditFlow.Application.Risk;
using AuditFlow.Domain.Risk;

namespace AuditFlow.Infrastructure.Risk;

public sealed class DemoExternalScoringGateway : IExternalScoringGateway
{
    public Task<int> CalculateAsync(RiskData data, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var score = (data.Severity * 12) + (data.Likelihood * 8) + (data.HasRegulatoryImpact ? 20 : 0);
        return Task.FromResult(Math.Min(score, 100));
    }
}
