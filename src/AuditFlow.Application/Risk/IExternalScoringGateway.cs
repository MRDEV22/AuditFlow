using AuditFlow.Domain.Risk;

namespace AuditFlow.Application.Risk;

public interface IExternalScoringGateway
{
    Task<int> CalculateAsync(RiskData data, CancellationToken cancellationToken);
}
