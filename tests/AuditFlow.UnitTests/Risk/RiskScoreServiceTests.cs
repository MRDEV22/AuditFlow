using AuditFlow.Application.Risk;
using AuditFlow.Domain.Risk;
using NSubstitute;

namespace AuditFlow.UnitTests.Risk;

public sealed class RiskScoreServiceTests
{
    [Fact]
    public async Task CalculateAsync_CallsDependenciesInExpectedOrder()
    {
        var repository = Substitute.For<IRiskDataRepository>();
        var gateway = Substitute.For<IExternalScoringGateway>();
        var auditId = Guid.NewGuid();
        var data = new RiskData(auditId, 4, 3, true);
        repository.GetAsync(auditId, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<RiskData?>(data));
        gateway.CalculateAsync(data, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(84));
        var service = new RiskScoreService(repository, gateway);

        var result = await service.CalculateAsync(auditId, CancellationToken.None);

        Assert.Equal(RiskScoreStatus.Found, result.Status);
        Assert.Equal(84, result.Score);
        Received.InOrder(() =>
        {
            repository.GetAsync(auditId, Arg.Any<CancellationToken>());
            gateway.CalculateAsync(data, Arg.Any<CancellationToken>());
        });
    }
}
