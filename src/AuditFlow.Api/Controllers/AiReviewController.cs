using AuditFlow.Application.AiReview;
using Microsoft.AspNetCore.Mvc;

namespace AuditFlow.Api.Controllers;

public sealed record AiReviewRequest(string FindingText);

[ApiController]
[Route("api/audits/{auditId:guid}/review-suggestion")]
public sealed class AiReviewController(AuditReviewService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AuditReviewSuggestion>> Suggest(
        Guid auditId,
        AiReviewRequest request,
        CancellationToken cancellationToken)
    {
        var suggestion = await service.SuggestAsync(request.FindingText, cancellationToken);
        return Ok(suggestion);
    }
}
