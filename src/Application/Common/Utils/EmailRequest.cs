using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Application.Common.Utils;

public abstract class EmailRequest : IRequest<Unit>
{
    public string To { get; set; } = default!;

    public string Subject { get; set; } = default!;

    [JsonIgnore]
    [ValidateNever]
    public string FacebookLink { get; set; } = default!;

    [JsonIgnore]
    [ValidateNever]
    public string TwitterLink { get; set; } = default!;

    [JsonIgnore]
    [ValidateNever]
    public string InstagramLink { get; set; } = default!;

    [JsonIgnore]
    [ValidateNever]
    public string LinkedInLink { get; set; } = default!;
}
