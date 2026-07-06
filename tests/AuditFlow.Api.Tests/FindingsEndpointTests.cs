using System.Net;
using System.Net.Http.Json;
using AuditFlow.Application.Findings;
using AuditFlow.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AuditFlow.Api.Tests;

public sealed class FindingsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public FindingsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_WhenFindingHasReviewer_ReturnsOk()
    {
        var response = await _client.GetAsync($"/api/findings/{DemoIds.FindingWithReviewer}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var finding = await response.Content.ReadFromJsonAsync<FindingDto>();
        Assert.Equal("Avery Reviewer", finding?.Reviewer?.DisplayName);
    }

    [Fact]
    public async Task Get_WhenFindingDoesNotExist_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/api/findings/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
