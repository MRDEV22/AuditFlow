using System.Collections.Concurrent;
using AuditFlow.Application.AuditTasks;
using AuditFlow.Domain.AuditTasks;

namespace AuditFlow.Infrastructure.AuditTasks;

public sealed class InMemoryAuditTaskRepository : IAuditTaskRepository
{
    private readonly ConcurrentDictionary<Guid, AuditTaskItem> _items = new();

    public InMemoryAuditTaskRepository()
    {
        _items[DemoIds.PendingTask] = new AuditTaskItem(
            DemoIds.PendingTask,
            "Collect access-review evidence",
            AuditTaskStatus.InProgress);
        _items[DemoIds.CompletedTask] = new AuditTaskItem(
            DemoIds.CompletedTask,
            "Confirm audit scope",
            AuditTaskStatus.Completed);
    }

    public Task<AuditTaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _items.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task SaveAsync(AuditTaskItem item, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _items[item.Id] = item;
        return Task.CompletedTask;
    }
}
