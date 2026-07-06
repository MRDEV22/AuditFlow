namespace AuditFlow.Infrastructure;

public static class DemoIds
{
    public static readonly Guid FindingWithReviewer = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid FindingWithoutReviewer = Guid.Parse("11111111-1111-1111-1111-111111111112");
    public static readonly Guid PendingTask = Guid.Parse("22222222-2222-2222-2222-222222222221");
    public static readonly Guid CompletedTask = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid AccessibleAudit = Guid.Parse("33333333-3333-3333-3333-333333333331");
    public static readonly Guid RestrictedAudit = Guid.Parse("33333333-3333-3333-3333-333333333332");
    public static readonly Guid RiskAudit = Guid.Parse("44444444-4444-4444-4444-444444444441");
    public static readonly Guid LegacyAudit = Guid.Parse("55555555-5555-5555-5555-555555555551");
    public static readonly Guid DashboardAuditOne = Guid.Parse("88888888-8888-8888-8888-888888888881");
    public static readonly Guid DashboardAuditTwo = Guid.Parse("88888888-8888-8888-8888-888888888882");
    public static readonly Guid OwnerOne = Guid.Parse("99999999-9999-9999-9999-999999999991");
    public static readonly Guid OwnerTwo = Guid.Parse("99999999-9999-9999-9999-999999999992");
}
