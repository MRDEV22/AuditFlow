using AuditFlow.Application.AuditTasks;
using Microsoft.AspNetCore.Mvc;

namespace AuditFlow.Api.Controllers;

[ApiController]
[Route("api/audit-tasks")]
public sealed class AuditTasksController(AuditTaskService service) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AuditTaskDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var task = await service.GetAsync(id, cancellationToken);
        return task is null ? NotFound() : Ok(task);
    }

    // Lab 02: add POST /{id}/complete as a thin HTTP boundary.
}
