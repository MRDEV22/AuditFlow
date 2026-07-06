using AuditFlow.Application.Dashboard;
using AuditFlow.Infrastructure.Dashboard;

namespace AuditFlow.UnitTests.Dashboard;

public sealed class DashboardServiceTests
{
    [Fact]
    public async Task GetAsync_ReturnsDashboardRows()
    {
        var repository = new InMemoryDashboardRepository();
        var service = new DashboardService(repository);

        var result = await service.GetAsync(CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.All(result, row => Assert.False(string.IsNullOrWhiteSpace(row.OwnerName)));
    }

    [Fact]
    public async Task UpdateTitleAsync_WhenAuditExists_ReturnsUpdated()
    {
        var repository = new InMemoryDashboardRepository();
        var service = new DashboardService(repository);
        var existing = (await repository.GetAuditsAsync(CancellationToken.None))[0];

        var result = await service.UpdateTitleAsync(
            existing.Id,
            "Updated title",
            existing.Version,
            CancellationToken.None);

        Assert.Equal(DashboardUpdateStatus.Updated, result.Status);
    }
}
