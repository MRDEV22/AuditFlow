namespace AuditFlow.Application.AiReview;

public sealed record AiProviderResponse(string RawOutput, int InputTokens, int OutputTokens);
