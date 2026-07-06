using AuditFlow.Api.Authentication;
using AuditFlow.Api.Middleware;
using AuditFlow.Application.AiReview;
using AuditFlow.Application.AuditTasks;
using AuditFlow.Application.Compliance;
using AuditFlow.Application.Dashboard;
using AuditFlow.Application.Findings;
using AuditFlow.Application.Legacy;
using AuditFlow.Application.Notes;
using AuditFlow.Application.Risk;
using AuditFlow.Infrastructure.AiReview;
using AuditFlow.Infrastructure.AuditTasks;
using AuditFlow.Infrastructure.Compliance;
using AuditFlow.Infrastructure.Dashboard;
using AuditFlow.Infrastructure.Findings;
using AuditFlow.Infrastructure.Legacy;
using AuditFlow.Infrastructure.Notes;
using AuditFlow.Infrastructure.Risk;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddAuthentication(HeaderAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, HeaderAuthenticationHandler>(
        HeaderAuthenticationHandler.SchemeName,
        _ => { });
builder.Services.AddAuthorization();

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddSingleton<IFindingRepository, InMemoryFindingRepository>();
builder.Services.AddScoped<FindingQueryService>();

builder.Services.AddSingleton<IAuditTaskRepository, InMemoryAuditTaskRepository>();
builder.Services.AddScoped<AuditTaskService>();

builder.Services.AddSingleton<INoteRepository, InMemoryNoteRepository>();
builder.Services.AddSingleton<IAuditAccessService, InMemoryAuditAccessService>();
builder.Services.AddScoped<NoteService>();

builder.Services.AddSingleton<IRiskDataRepository, InMemoryRiskDataRepository>();
builder.Services.AddSingleton<IExternalScoringGateway, DemoExternalScoringGateway>();
builder.Services.AddScoped<RiskScoreService>();

builder.Services.AddSingleton<ILegacyAuditStore, InMemoryLegacyAuditStore>();
builder.Services.AddSingleton<IEmailClient, LoggingEmailClient>();

builder.Services.AddHttpClient<IComplianceClient, ComplianceClient>(client =>
{
    client.BaseAddress = new Uri("https://compliance.invalid/");
    // Lab 06: the integration currently has no explicit bounded timeout policy.
    client.Timeout = Timeout.InfiniteTimeSpan;
});
builder.Services.AddScoped<ComplianceService>();

builder.Services.AddSingleton<IAiReviewProvider, DemoAiReviewProvider>();
builder.Services.AddScoped<AuditReviewService>();

builder.Services.AddSingleton<IDashboardRepository, InMemoryDashboardRepository>();
builder.Services.AddScoped<DashboardService>();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Ok(new
{
    service = "AuditFlow Interview Labs",
    status = "ready"
}));

app.Run();

public partial class Program
{
}
