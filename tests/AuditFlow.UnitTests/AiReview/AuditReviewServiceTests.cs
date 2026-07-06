using System.Text.Json;
using AuditFlow.Application.AiReview;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace AuditFlow.UnitTests.AiReview;

public sealed class AuditReviewServiceTests
{
    [Fact]
    public async Task SuggestAsync_WhenProviderReturnsValidJson_ReturnsSuggestion()
    {
        var provider = Substitute.For<IAiReviewProvider>();
        var expected = new AuditReviewSuggestion("High", "Privileged access remains active.");
        provider.GenerateAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new AiProviderResponse(
                JsonSerializer.Serialize(expected, new JsonSerializerOptions(JsonSerializerDefaults.Web)),
                20,
                10)));
        var service = new AuditReviewService(
            provider,
            NullLogger<AuditReviewService>.Instance);

        var result = await service.SuggestAsync(
            "A former administrator still has access.",
            CancellationToken.None);

        Assert.Equal(expected, result);
    }
}
