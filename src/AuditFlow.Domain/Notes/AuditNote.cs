namespace AuditFlow.Domain.Notes;

public sealed record AuditNote(
    Guid Id,
    Guid AuditId,
    string AuthorUserId,
    string Content,
    DateTimeOffset CreatedAtUtc);
