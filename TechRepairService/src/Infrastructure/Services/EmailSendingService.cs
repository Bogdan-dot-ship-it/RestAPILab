using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class EmailSendingService(ILogger<EmailSendingService> logger) : IEmailSendingService
{
    public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending email to {To} with subject '{Subject}': {Body}", to, subject, body);
        return Task.CompletedTask;
    }
}