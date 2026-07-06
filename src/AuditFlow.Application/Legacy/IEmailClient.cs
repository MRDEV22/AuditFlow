namespace AuditFlow.Application.Legacy;

public interface IEmailClient
{
    Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken);
}
