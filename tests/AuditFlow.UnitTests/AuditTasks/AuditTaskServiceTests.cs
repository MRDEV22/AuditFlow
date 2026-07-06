using AuditFlow.Application.AuditTasks;
using AuditFlow.Domain.AuditTasks;
using NSubstitute;

namespace AuditFlow.UnitTests.AuditTasks;

public sealed class AuditTaskServiceTests
{
    [Fact]
    public async Task GetAsync_WhenTaskExists_ReturnsMappedTask()
    {
        var repository = Substitute.For<IAuditTaskRepository>();
        var id = Guid.NewGuid();
        repository.GetByIdAsync(id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<AuditTaskItem?>(
                new AuditTaskItem(id, "Collect evidence", AuditTaskStatus.InProgress)));
        var service = new AuditTaskService(repository);

        var result = await service.GetAsync(id, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(AuditTaskStatus.InProgress, result.Status);
    }
}
