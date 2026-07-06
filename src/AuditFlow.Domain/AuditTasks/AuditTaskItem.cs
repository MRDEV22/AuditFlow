namespace AuditFlow.Domain.AuditTasks;

public enum AuditTaskStatus
{
    Pending,
    InProgress,
    Completed
}

public enum TaskCompletionOutcome
{
    Completed,
    AlreadyCompleted
}

public sealed class AuditTaskItem
{
    public AuditTaskItem(Guid id, string title, AuditTaskStatus status)
    {
        Id = id;
        Title = title;
        Status = status;
    }

    public Guid Id { get; }
    public string Title { get; }
    public AuditTaskStatus Status { get; private set; }
    public string? CompletionComment { get; private set; }
    public DateTimeOffset? CompletedAtUtc { get; private set; }

    public TaskCompletionOutcome Complete(string? comment, DateTimeOffset completedAtUtc)
    {
        if (Status == AuditTaskStatus.Completed)
        {
            return TaskCompletionOutcome.AlreadyCompleted;
        }

        Status = AuditTaskStatus.Completed;
        CompletionComment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
        CompletedAtUtc = completedAtUtc;
        return TaskCompletionOutcome.Completed;
    }
}
