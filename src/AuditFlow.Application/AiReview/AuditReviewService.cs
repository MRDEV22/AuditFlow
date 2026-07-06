using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace AuditFlow.Application.AiReview;

public sealed class AuditReviewService(
    IAiReviewProvider provider,
    ILogger<AuditReviewService> logger)
{
    public async Task<AuditReviewSuggestion> SuggestAsync(
        string findingText,
        CancellationToken cancellationToken)
    {
        // Lab 07: this prototype deliberately treats model input/output too trustingly.
        logger.LogInformation("Generating AI review for finding text: {FindingText}", findingText);

        var prompt = $"Classify this audit finding as Low, Medium, or High and explain why: {findingText}";
        var response = await provider.GenerateAsync(prompt, cancellationToken);

        return JsonSerializer.Deserialize<AuditReviewSuggestion>(
            response.RawOutput,
            new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }
}
