using System.Collections.Concurrent;
using AuditFlow.Application.Notes;
using AuditFlow.Domain.Notes;

namespace AuditFlow.Infrastructure.Notes;

public sealed class InMemoryNoteRepository : INoteRepository
{
    private readonly ConcurrentDictionary<Guid, AuditNote> _notes = new();

    public IReadOnlyCollection<AuditNote> Notes => _notes.Values.ToArray();

    public Task AddAsync(AuditNote note, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _notes[note.Id] = note;
        return Task.CompletedTask;
    }
}
