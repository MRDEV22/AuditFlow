namespace AuditFlow.Domain.Legacy;

public sealed record LegacyAudit(Guid Id, string Name, string OwnerEmail);
