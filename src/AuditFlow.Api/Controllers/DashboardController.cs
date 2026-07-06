using AuditFlow.Application.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace AuditFlow.Api.Controllers;

public sealed record UpdateAuditTitleRequest(string Title, int Version);

[ApiController]
[Route("api/dashboard/audits")]
public sealed class DashboardController(DashboardService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DashboardRow>>> Get(CancellationToken cancellationToken)
    {
        var rows = await service.GetAsync(cancellationToken);
        return Ok(rows);
    }

    [HttpPut("{auditId:guid}/title")]
    public async Task<IActionResult> UpdateTitle(
        Guid auditId,
        UpdateAuditTitleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateTitleAsync(
            auditId,
            request.Title,
            request.Version,
            cancellationToken);

        return result.Status switch
        {
            DashboardUpdateStatus.NotFound => NotFound(),
            DashboardUpdateStatus.Conflict => Conflict(),
            _ => Ok(new { version = result.NewVersion })
        };
    }
}
