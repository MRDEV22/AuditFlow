namespace AuditFlow.Application.AuditTasks;

public sealed class AuditTaskService(IAuditTaskRepository repository)
{
    public async Task<AuditTaskDto?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken);
        return item is null
            ? null
            : new AuditTaskDto(item.Id, item.Title, item.Status, item.CompletionComment);
    }

    // Lab 02: add the completion use case here rather than duplicating domain rules in the controller.
}
