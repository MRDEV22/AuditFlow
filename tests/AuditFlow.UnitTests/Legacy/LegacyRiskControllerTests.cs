using AuditFlow.Api.Controllers;
using AuditFlow.Application.Legacy;
using AuditFlow.Domain.Legacy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace AuditFlow.UnitTests.Legacy;

public sealed class LegacyRiskControllerTests
{
    [Fact]
    public async Task CalculateAndNotify_ForValidRequest_ReturnsScore()
    {
        var store = Substitute.For<ILegacyAuditStore>();
        var email = Substitute.For<IEmailClient>();
        var auditId = Guid.NewGuid();
        store.GetAsync(auditId, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<LegacyAudit?>(
                new LegacyAudit(auditId, "Access audit", "owner@example.test")));
        var controller = new LegacyRiskController(
            store,
            email,
            NullLogger<LegacyRiskController>.Instance);

        var result = await controller.CalculateAndNotify(
            auditId,
            new LegacyRiskRequest(Severity: 4, Likelihood: 3, RecipientEmail: "reviewer@example.test"),
            CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
        await email.Received(1).SendAsync(
            "reviewer@example.test",
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
    }
}
