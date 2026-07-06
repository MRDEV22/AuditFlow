using AuditFlow.Domain.Findings;

namespace AuditFlow.Application.Findings;

public interface IFindingRepository
{
    Task<Finding?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
