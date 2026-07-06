using AuditFlow.Application.Notes;
using AuditFlow.Domain.Notes;
using NSubstitute;

namespace AuditFlow.UnitTests.Notes;

public sealed class NoteServiceTests
{
    [Fact]
    public async Task CreateAsync_PersistsCreatedNote()
    {
        var repository = Substitute.For<INoteRepository>();
        var service = new NoteService(repository, TimeProvider.System);
        var auditId = Guid.NewGuid();

        var result = await service.CreateAsync(
            auditId,
            "alice",
            "Evidence reviewed.",
            CancellationToken.None);

        Assert.Equal(auditId, result.AuditId);
        Assert.Equal("alice", result.AuthorUserId);
        await repository.Received(1).AddAsync(
            Arg.Is<AuditNote>(note => note.Id == result.Id),
            Arg.Any<CancellationToken>());
    }
}
