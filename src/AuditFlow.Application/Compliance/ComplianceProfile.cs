namespace AuditFlow.Application.Compliance;

public sealed record ComplianceProfile(Guid AuditId, string Rating, DateTimeOffset AssessedAtUtc);
