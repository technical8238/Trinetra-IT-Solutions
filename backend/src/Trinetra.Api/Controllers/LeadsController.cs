using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trinetra.Application.Leads;

namespace Trinetra.Api.Controllers;

[ApiController]
[Route("api/v1/leads")]
public sealed class LeadsController : ControllerBase
{
    private readonly IMediator mediator;

    public LeadsController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpPost("contact")]
    public Task<IActionResult> Contact([FromBody] SubmitConsultationCommand command, CancellationToken cancellationToken)
    {
        return Submit(command with { Source = "contact" }, cancellationToken);
    }

    [HttpPost("consultation")]
    public Task<IActionResult> Consultation([FromBody] SubmitConsultationCommand command, CancellationToken cancellationToken)
    {
        return Submit(command with { Source = "consultation" }, cancellationToken);
    }

    [HttpPost("download")]
    public Task<IActionResult> Download([FromBody] SubmitConsultationCommand command, CancellationToken cancellationToken)
    {
        return Submit(command with { Source = "resource_download" }, cancellationToken);
    }

    [HttpPost("newsletter")]
    public IActionResult Newsletter([FromBody] NewsletterRequest request)
    {
        return Accepted(new { request.Email, status = "subscribed" });
    }

    private async Task<IActionResult> Submit(SubmitConsultationCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return Created($"/api/v1/admin/leads/{result.Id}", result);
    }
}

public sealed record NewsletterRequest(string Email, string Locale);

