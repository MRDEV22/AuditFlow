using AuditFlow.Application.Legacy;
using Microsoft.Extensions.Logging;

namespace AuditFlow.Infrastructure.Legacy;

public sealed class LoggingEmailClient(ILogger<LoggingEmailClient> logger) : IEmailClient
{
    public Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        logger.LogInformation(
            "Demo email sent to {Recipient} with subject {Subject}; body length {BodyLength}",
            recipient,
            subject,
            body.Length);
        return Task.CompletedTask;
    }
}
