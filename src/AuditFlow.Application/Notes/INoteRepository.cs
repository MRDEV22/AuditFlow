using AuditFlow.Domain.Notes;

namespace AuditFlow.Application.Notes;

public interface INoteRepository
{
    Task AddAsync(AuditNote note, CancellationToken cancellationToken);
}
