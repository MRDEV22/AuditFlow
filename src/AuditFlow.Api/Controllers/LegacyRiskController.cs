using AuditFlow.Application.Legacy;
using Microsoft.AspNetCore.Mvc;

namespace AuditFlow.Api.Controllers;

public sealed record LegacyRiskRequest(int Severity, int Likelihood, string RecipientEmail);

[ApiController]
[Route("api/legacy/audits/{auditId:guid}/risk-notification")]
public sealed class LegacyRiskController(
    ILegacyAuditStore auditStore,
    IEmailClient emailClient,
    ILogger<LegacyRiskController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CalculateAndNotify(
        Guid auditId,
        LegacyRiskRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Severity is < 1 or > 5 || request.Likelihood is < 1 or > 5)
        {
            return BadRequest(new { error = "Severity and likelihood must be between 1 and 5." });
        }

        var audit = await auditStore.GetAsync(auditId, cancellationToken);
        if (audit is null)
        {
            return NotFound();
        }

        var weightedSeverity = request.Severity * 12;
        var weightedLikelihood = request.Likelihood * 8;
        var score = Math.Min(weightedSeverity + weightedLikelihood, 100);

        // Lab 05: product needs this threshold to be configurable and validated, with value 80.
        var isHighRisk = score >= 70;
        var classification = isHighRisk ? "High" : "Standard";
        var subject = $"{classification} risk: {audit.Name}";
        var body = $"Audit '{audit.Name}' has calculated risk score {score}.";

        await emailClient.SendAsync(
            request.RecipientEmail,
            subject,
            body,
            cancellationToken);

        logger.LogInformation(
            "Risk notification sent for audit {AuditId} with score {Score}",
            auditId,
            score);

        return Ok(new { score, classification });
    }
}
