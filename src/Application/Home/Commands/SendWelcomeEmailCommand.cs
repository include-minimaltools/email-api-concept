using Application.Common.Utils;

namespace Application.Home.Commands;

public class SendWelcomeEmailCommand : EmailRequest
{
    public string Name { get; set; } = default!;

    public DateTime RegisteredAt { get; set; }

    public string LoginUrl { get; set; } = default!;
}