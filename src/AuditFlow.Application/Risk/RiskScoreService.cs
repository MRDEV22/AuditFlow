namespace AuditFlow.Application.Risk;

public sealed class RiskScoreService(
    IRiskDataRepository repository,
    IExternalScoringGateway scoringGateway)
{
    public async Task<RiskScoreResult> CalculateAsync(Guid auditId, CancellationToken cancellationToken)
    {
        var data = await repository.GetAsync(auditId, cancellationToken);
        if (data is null)
        {
            return RiskScoreResult.NotFound();
        }

        var score = await scoringGateway.CalculateAsync(data, cancellationToken);
        return RiskScoreResult.Found(score);
    }
}
