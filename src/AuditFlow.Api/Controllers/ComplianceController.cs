using AuditFlow.Application.Compliance;
using Microsoft.AspNetCore.Mvc;

namespace AuditFlow.Api.Controllers;

[ApiController]
[Route("api/audits/{auditId:guid}/compliance-profile")]
public sealed class ComplianceController(ComplianceService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid auditId, CancellationToken cancellationToken)
    {
        var profile = await service.GetProfileAsync(auditId, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }
}
