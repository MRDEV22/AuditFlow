using System.Security.Claims;
using AuditFlow.Application.Notes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuditFlow.Api.Controllers;

public sealed record CreateNoteRequest(string Content);

[ApiController]
[Authorize]
[Route("api/audits/{auditId:guid}/notes")]
public sealed class NotesController(
    NoteService service,
    ILogger<NotesController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        Guid auditId,
        CreateNoteRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Lab 03: this logs sensitive user content and performs no object-level authorization.
        logger.LogInformation(
            "Creating note for audit {AuditId}: {NoteContent}",
            auditId,
            request.Content);

        try
        {
            var note = await service.CreateAsync(
                auditId,
                userId,
                request.Content,
                cancellationToken);
            return Created($"/api/audits/{auditId}/notes/{note.Id}", new { note.Id });
        }
        catch (Exception exception)
        {
            // Lab 03: this leaks internal exception details and bypasses centralized handling.
            return Problem(
                title: "Unable to create note",
                detail: exception.Message,
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
