using System.Net;
using System.Net.Http.Json;
using AuditFlow.Application.Compliance;

namespace AuditFlow.Infrastructure.Compliance;

public sealed class ComplianceClient(HttpClient httpClient) : IComplianceClient
{
    public async Task<ComplianceProfile?> GetProfileAsync(
        Guid auditId,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(
            $"profiles/{auditId}",
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ComplianceProfile>(cancellationToken);
    }
}
