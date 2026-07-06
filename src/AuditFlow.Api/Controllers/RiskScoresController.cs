using AuditFlow.Application.Risk;
using Microsoft.AspNetCore.Mvc;

namespace AuditFlow.Api.Controllers;

[ApiController]
[Route("api/audits/{auditId:guid}/risk-score")]
public sealed class RiskScoresController(RiskScoreService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid auditId, CancellationToken cancellationToken)
    {
        var result = await service.CalculateAsync(auditId, cancellationToken);
        return result.Status == RiskScoreStatus.NotFound
            ? NotFound()
            : Ok(new { score = result.Score });
    }
}
