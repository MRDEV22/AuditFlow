namespace AuditFlow.Application.Notes;

public interface IAuditAccessService
{
    Task<bool> CanAccessAsync(string userId, Guid auditId, CancellationToken cancellationToken);
}
