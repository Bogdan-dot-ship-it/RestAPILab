using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;

namespace Tests.Common.TestDoubles;

public record SentEmail(string To, string Subject, string Body);

public class InMemoryEmailSendingService : IEmailSendingService
{
    private readonly ConcurrentBag<SentEmail> _sentEmails = [];

    public IReadOnlyCollection<SentEmail> SentEmails => _sentEmails.ToArray();

    public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken)
    {
        _sentEmails.Add(new SentEmail(to, subject, body));
        return Task.CompletedTask;
    }

    public void Clear() => _sentEmails.Clear();
}