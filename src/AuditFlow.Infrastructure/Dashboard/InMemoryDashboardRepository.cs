using System.Collections.Concurrent;
using AuditFlow.Application.Dashboard;
using AuditFlow.Domain.Common;
using AuditFlow.Domain.Dashboard;

namespace AuditFlow.Infrastructure.Dashboard;

public sealed class InMemoryDashboardRepository : IDashboardRepository
{
    private readonly ConcurrentDictionary<Guid, AuditDashboardRecord> _audits = new();
    private readonly IReadOnlyDictionary<Guid, string> _owners;
    private int _ownerLookupCount;

    public InMemoryDashboardRepository()
    {
        _audits[DemoIds.DashboardAuditOne] = new AuditDashboardRecord(
            DemoIds.DashboardAuditOne,
            "Identity governance",
            DemoIds.OwnerOne,
            openFindings: 3,
            version: 1);
        _audits[DemoIds.DashboardAuditTwo] = new AuditDashboardRecord(
            DemoIds.DashboardAuditTwo,
            "Third-party access",
            DemoIds.OwnerTwo,
            openFindings: 1,
            version: 4);

        _owners = new Dictionary<Guid, string>
        {
            [DemoIds.OwnerOne] = "Morgan Owner",
            [DemoIds.OwnerTwo] = "Riley Owner"
        };
    }

    public int OwnerLookupCount => Volatile.Read(ref _ownerLookupCount);

    public Task<IReadOnlyList<AuditDashboardRecord>> GetAuditsAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<AuditDashboardRecord> result = _audits.Values.OrderBy(x => x.Title).ToArray();
        return Task.FromResult(result);
    }

    public Task<string> GetOwnerNameAsync(Guid ownerId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Interlocked.Increment(ref _ownerLookupCount);
        return Task.FromResult(_owners[ownerId]);
    }

    public Task<IReadOnlyList<DashboardRow>> GetDashboardRowsAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<DashboardRow> rows = _audits.Values
            .OrderBy(x => x.Title)
            .Select(x => new DashboardRow(
                x.Id,
                x.Title,
                _owners[x.OwnerId],
                x.OpenFindings,
                x.Version))
            .ToArray();
        return Task.FromResult(rows);
    }

    public Task<AuditDashboardRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _audits.TryGetValue(id, out var audit);
        return Task.FromResult(audit);
    }

    public Task UpdateTitleAsync(
        Guid id,
        string title,
        int? expectedVersion,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_audits.TryGetValue(id, out var audit))
        {
            return Task.CompletedTask;
        }

        if (expectedVersion.HasValue && audit.Version != expectedVersion.Value)
        {
            throw new ConcurrencyConflictException(
                $"Audit {id} has version {audit.Version}, expected {expectedVersion.Value}.");
        }

        audit.Rename(title);
        return Task.CompletedTask;
    }
}
