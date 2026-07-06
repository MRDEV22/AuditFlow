namespace AuditFlow.Domain.Dashboard;

public sealed class AuditDashboardRecord
{
    public AuditDashboardRecord(Guid id, string title, Guid ownerId, int openFindings, int version)
    {
        Id = id;
        Title = title;
        OwnerId = ownerId;
        OpenFindings = openFindings;
        Version = version;
    }

    public Guid Id { get; }
    public string Title { get; private set; }
    public Guid OwnerId { get; }
    public int OpenFindings { get; }
    public int Version { get; private set; }

    public void Rename(string title)
    {
        Title = title;
        Version++;
    }
}
