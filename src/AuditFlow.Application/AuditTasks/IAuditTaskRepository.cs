using AuditFlow.Domain.AuditTasks;

namespace AuditFlow.Application.AuditTasks;

public interface IAuditTaskRepository
{
    Task<AuditTaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task SaveAsync(AuditTaskItem item, CancellationToken cancellationToken);
}
