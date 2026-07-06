using AuditFlow.Application.Findings;
using Microsoft.AspNetCore.Mvc;

namespace AuditFlow.Api.Controllers;

[ApiController]
[Route("api/findings")]
public sealed class FindingsController(FindingQueryService service) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType<FindingDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FindingDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var finding = await service.GetAsync(id, cancellationToken);
        return finding is null ? NotFound() : Ok(finding);
    }
}
