namespace AuditFlow.Application.Findings;

public sealed record FindingDto(Guid Id, string Title, string Description, ReviewerDto? Reviewer);
public sealed record ReviewerDto(Guid Id, string DisplayName);
