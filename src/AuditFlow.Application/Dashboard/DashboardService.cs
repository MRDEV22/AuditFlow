namespace AuditFlow.Application.Dashboard;

public sealed class DashboardService(IDashboardRepository repository)
{
    public async Task<IReadOnlyList<DashboardRow>> GetAsync(CancellationToken cancellationToken)
    {
        var audits = await repository.GetAuditsAsync(cancellationToken);
        var rows = new List<DashboardRow>(audits.Count);

        // Lab 08: this performs one owner lookup per row even though a projected query exists.
        foreach (var audit in audits)
        {
            var ownerName = await repository.GetOwnerNameAsync(audit.OwnerId, cancellationToken);
            rows.Add(new DashboardRow(
                audit.Id,
                audit.Title,
                ownerName,
                audit.OpenFindings,
                audit.Version));
        }

        return rows;
    }

    public async Task<DashboardUpdateResult> UpdateTitleAsync(
        Guid auditId,
        string title,
        int version,
        CancellationToken cancellationToken)
    {
        var existing = await repository.GetByIdAsync(auditId, cancellationToken);
        if (existing is null)
        {
            return new DashboardUpdateResult(DashboardUpdateStatus.NotFound);
        }

        // Lab 08: the client supplied version is currently ignored, so a concurrent change can be overwritten.
        await repository.UpdateTitleAsync(auditId, title, expectedVersion: null, cancellationToken: cancellationToken);
        return new DashboardUpdateResult(DashboardUpdateStatus.Updated, existing.Version);
    }
}
