using AuditFlow.Domain.Dashboard;

namespace AuditFlow.Application.Dashboard;

public interface IDashboardRepository
{
    Task<IReadOnlyList<AuditDashboardRecord>> GetAuditsAsync(CancellationToken cancellationToken);
    Task<string> GetOwnerNameAsync(Guid ownerId, CancellationToken cancellationToken);
    Task<IReadOnlyList<DashboardRow>> GetDashboardRowsAsync(CancellationToken cancellationToken);
    Task<AuditDashboardRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task UpdateTitleAsync(Guid id, string title, int? expectedVersion, CancellationToken cancellationToken);
}
