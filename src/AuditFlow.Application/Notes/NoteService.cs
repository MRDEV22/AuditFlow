using AuditFlow.Domain.Notes;

namespace AuditFlow.Application.Notes;

public sealed class NoteService(INoteRepository repository, TimeProvider timeProvider)
{
    public async Task<AuditNote> CreateAsync(
        Guid auditId,
        string userId,
        string content,
        CancellationToken cancellationToken)
    {
        var note = new AuditNote(Guid.NewGuid(), auditId, userId, content, timeProvider.GetUtcNow());
        await repository.AddAsync(note, cancellationToken);
        return note;
    }
}
