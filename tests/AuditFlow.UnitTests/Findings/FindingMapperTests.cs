using AuditFlow.Application.Findings;
using AuditFlow.Domain.Findings;

namespace AuditFlow.UnitTests.Findings;

public sealed class FindingMapperTests
{
    [Fact]
    public void ToDto_WhenReviewerExists_MapsReviewer()
    {
        var finding = new Finding(
            Guid.NewGuid(),
            "Missing approval",
            "Evidence is incomplete.",
            new ReviewerMetadata(Guid.NewGuid(), "Reviewer One"));

        var result = FindingMapper.ToDto(finding);

        Assert.Equal("Reviewer One", result.Reviewer?.DisplayName);
    }
}
