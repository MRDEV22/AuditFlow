namespace AuditFlow.Application.Risk;

public enum RiskScoreStatus
{
    Found,
    NotFound
}

public sealed record RiskScoreResult(RiskScoreStatus Status, int? Score)
{
    public static RiskScoreResult Found(int score) => new(RiskScoreStatus.Found, score);
    public static RiskScoreResult NotFound() => new(RiskScoreStatus.NotFound, null);
}
