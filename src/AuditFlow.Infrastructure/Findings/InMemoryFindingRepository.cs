using AuditFlow.Application.Findings;
using AuditFlow.Domain.Findings;

namespace AuditFlow.Infrastructure.Findings;

public sealed class InMemoryFindingRepository : IFindingRepository
{
    private readonly IReadOnlyDictionary<Guid, Finding> _findings;

    public InMemoryFindingRepository()
    {
        var reviewer = new ReviewerMetadata(
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            "Avery Reviewer");

        _findings = new Dictionary<Guid, Finding>
        {
            [DemoIds.FindingWithReviewer] = new(
                DemoIds.FindingWithReviewer,
                "Access review evidence is incomplete",
                "Quarterly access review evidence is missing one approval.",
                reviewer),
            [DemoIds.FindingWithoutReviewer] = new(
                DemoIds.FindingWithoutReviewer,
                "Reviewer not assigned",
                "This finding is valid even when reviewer metadata has not been assigned.",
                reviewer: null)
        };
    }

    public Task<Finding?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _findings.TryGetValue(id, out var finding);
        return Task.FromResult(finding);
    }
}
