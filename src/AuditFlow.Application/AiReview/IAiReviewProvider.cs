namespace AuditFlow.Application.AiReview;

public interface IAiReviewProvider
{
    Task<AiProviderResponse> GenerateAsync(string prompt, CancellationToken cancellationToken);
}
