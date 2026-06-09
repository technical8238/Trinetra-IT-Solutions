using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trinetra.Application.Appointments;

namespace Trinetra.Api.Controllers;

[ApiController]
[Route("api/v1/appointments")]
public sealed class AppointmentsController : ControllerBase
{
    private readonly IMediator mediator;

    public AppointmentsController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpGet("availability")]
    public IActionResult Availability([FromQuery] DateOnly date)
    {
        var slots = Enumerable.Range(10, 7)
            .Select(hour => new
            {
                startsAt = date.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.FromHours(hour))),
                endsAt = date.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.FromHours(hour + 1)))
            });

        return Ok(slots);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return Created($"/api/v1/admin/appointments/{result.Id}", result);
    }
}

