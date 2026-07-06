using AuditFlow.Domain.Findings;

namespace AuditFlow.Application.Findings;

public static class FindingMapper
{
    public static FindingDto ToDto(Finding finding)
    {
        // Lab 01: this assumption is not valid for every persisted finding.
        var reviewer = new ReviewerDto(
            finding.Reviewer!.Id,
            finding.Reviewer.DisplayName);

        return new FindingDto(finding.Id, finding.Title, finding.Description, reviewer);
    }
}
