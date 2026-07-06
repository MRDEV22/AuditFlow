namespace AuditFlow.Domain.Risk;

public sealed record RiskData(Guid AuditId, int Severity, int Likelihood, bool HasRegulatoryImpact);
