using AuditFlow.Domain.AuditTasks;

namespace AuditFlow.Application.AuditTasks;

public sealed record AuditTaskDto(Guid Id, string Title, AuditTaskStatus Status, string? CompletionComment);
