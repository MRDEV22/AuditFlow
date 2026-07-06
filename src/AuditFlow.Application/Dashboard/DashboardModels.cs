using AuditFlow.Domain.Dashboard;

namespace AuditFlow.Application.Dashboard;

public sealed record DashboardRow(Guid Id, string Title, string OwnerName, int OpenFindings, int Version);

public enum DashboardUpdateStatus
{
    Updated,
    NotFound,
    Conflict
}

public sealed record DashboardUpdateResult(DashboardUpdateStatus Status, int? NewVersion = null);
