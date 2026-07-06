using System.Text.Json;
using AuditFlow.Application.AiReview;

namespace AuditFlow.Infrastructure.AiReview;

public sealed class DemoAiReviewProvider : IAiReviewProvider
{
    public async Task<AiProviderResponse> GenerateAsync(
        string prompt,
        CancellationToken cancellationToken)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(25), cancellationToken);

        var category = prompt.Contains("administrator", StringComparison.OrdinalIgnoreCase)
            ? "High"
            : "Medium";
        var rationale = category == "High"
            ? "The text suggests elevated privileged-access risk."
            : "The issue requires review but does not clearly indicate immediate critical impact.";

        var raw = JsonSerializer.Serialize(
            new AuditReviewSuggestion(category, rationale),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        return new AiProviderResponse(raw, InputTokens: 80, OutputTokens: 24);
    }
}
