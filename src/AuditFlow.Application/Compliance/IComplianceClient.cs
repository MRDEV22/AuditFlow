namespace AuditFlow.Application.Compliance;

public interface IComplianceClient
{
    Task<ComplianceProfile?> GetProfileAsync(Guid auditId, CancellationToken cancellationToken);
}
