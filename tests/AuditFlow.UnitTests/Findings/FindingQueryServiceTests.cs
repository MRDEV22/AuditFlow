using AuditFlow.Application.Findings;
using NSubstitute;

namespace AuditFlow.UnitTests.Findings;

public sealed class FindingQueryServiceTests
{
    [Fact]
    public async Task GetAsync_WhenFindingDoesNotExist_ReturnsNull()
    {
        var repository = Substitute.For<IFindingRepository>();
        repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<AuditFlow.Domain.Findings.Finding?>(null));
        var service = new FindingQueryService(repository);

        var result = await service.GetAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(result);
    }
}
