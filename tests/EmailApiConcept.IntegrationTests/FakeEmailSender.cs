using Application.Common.Interfaces;

namespace EmailApiConcept.IntegrationTests;

public class FakeEmailSender : IEmailSender
{
    public string? LastTo { get; private set; }
    public string? LastSubject { get; private set; }
    public string? LastBody { get; private set; }

    public Task SendAsync(string to, string subject, string htmlBody)
    {
        LastTo = to;
        LastSubject = subject;
        LastBody = htmlBody;
        return Task.CompletedTask;
    }
}
