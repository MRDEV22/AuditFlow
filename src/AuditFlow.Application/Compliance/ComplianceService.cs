namespace AuditFlow.Application.Compliance;

public sealed class ComplianceService(IComplianceClient client)
{
    public Task<ComplianceProfile?> GetProfileAsync(Guid auditId, CancellationToken cancellationToken) =>
        client.GetProfileAsync(auditId, cancellationToken);
}
