using System.Net;
using System.Text.Json;
using AuditFlow.Application.Compliance;
using AuditFlow.Infrastructure.Compliance;

namespace AuditFlow.UnitTests.Compliance;

public sealed class ComplianceClientTests
{
    [Fact]
    public async Task GetProfileAsync_WhenResponseIsSuccessful_ReturnsProfile()
    {
        var expected = new ComplianceProfile(Guid.NewGuid(), "Compliant", DateTimeOffset.UtcNow);
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(expected, new JsonSerializerOptions(JsonSerializerDefaults.Web)),
                System.Text.Encoding.UTF8,
                "application/json")
        });
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://compliance.test/")
        };
        var client = new ComplianceClient(httpClient);

        var result = await client.GetProfileAsync(expected.AuditId, CancellationToken.None);

        Assert.Equal(expected, result);
    }

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(responseFactory(request));
        }
    }
}
