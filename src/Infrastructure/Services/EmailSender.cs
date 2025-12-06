using System.Net;
using System.Net.Mail;
using Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;

public class EmailSender(IConfiguration config) : IEmailSender
{
    private readonly IConfiguration _config = config;

    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        using var client = new SmtpClient(
            _config["Smtp:Host"],
            int.Parse(_config["Smtp:Port"]!)
        )
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(
                _config["Smtp:User"],
                _config["Smtp:Password"])
        };

        var msg = new MailMessage
        {
            From = new MailAddress(_config["Smtp:From"]!),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        msg.To.Add(to);

        await client.SendMailAsync(msg);
    }
}
