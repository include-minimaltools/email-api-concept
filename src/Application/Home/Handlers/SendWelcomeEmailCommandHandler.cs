using Application.Common.Configurations;
using Application.Common.Interfaces;
using Application.Home.Commands;
using MediatR;
using Microsoft.Extensions.Options;

namespace Application.Home.Handlers;

public class SendWelcomeEmailCommandHandler(
    IEmailSender emailSender,
    IRazorEmailRenderer razorEmailRenderer,
    IOptions<EmailProperties> emailPropertiesOptions
) : IRequestHandler<SendWelcomeEmailCommand, Unit>
{
    private readonly EmailProperties _emailProperties = emailPropertiesOptions.Value;

    public async Task<Unit> Handle(
        SendWelcomeEmailCommand request,
        CancellationToken cancellationToken)
    {
        request.FacebookLink = _emailProperties.FacebookLink;
        request.TwitterLink = _emailProperties.TwitterLink;
        request.InstagramLink = _emailProperties.InstagramLink;
        request.LinkedInLink = _emailProperties.LinkedInLink;

        var html = await razorEmailRenderer.RenderAsync("/EmailTemplates/Emails/WelcomeEmail.cshtml", request);

        await emailSender.SendAsync(
            to: request.To,
            subject: request.Subject,
            htmlBody: html
        );

        return Unit.Value;
    }
}