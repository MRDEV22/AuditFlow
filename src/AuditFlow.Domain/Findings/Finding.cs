namespace AuditFlow.Domain.Findings;

public sealed class Finding
{
    public Finding(Guid id, string title, string description, ReviewerMetadata? reviewer)
    {
        Id = id;
        Title = title;
        Description = description;
        Reviewer = reviewer;
    }

    public Guid Id { get; }
    public string Title { get; }
    public string Description { get; }
    public ReviewerMetadata? Reviewer { get; }
}

public sealed record ReviewerMetadata(Guid Id, string DisplayName);
