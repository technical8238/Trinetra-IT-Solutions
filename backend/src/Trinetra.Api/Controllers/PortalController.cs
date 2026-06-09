using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Trinetra.Api.Controllers;

[ApiController]
[Authorize(Policy = "client")]
[Route("api/v1/portal")]
public sealed class PortalController : ControllerBase
{
    [HttpGet("projects")]
    public IActionResult Projects()
    {
        return Ok(new[]
        {
            new { id = Guid.NewGuid(), name = "Enterprise Web Platform", status = "In Progress", progressPercent = 62 }
        });
    }

    [HttpGet("invoices")]
    public IActionResult Invoices()
    {
        return Ok(Array.Empty<object>());
    }

    [HttpGet("documents")]
    public IActionResult Documents()
    {
        return Ok(Array.Empty<object>());
    }

    [HttpGet("tickets")]
    public IActionResult Tickets()
    {
        return Ok(Array.Empty<object>());
    }

    [HttpPost("tickets")]
    public IActionResult CreateTicket([FromBody] CreateTicketRequest request)
    {
        return Created("/api/v1/portal/tickets", new { id = Guid.NewGuid(), request.Subject, status = "Open" });
    }
}

public sealed record CreateTicketRequest(string Subject, string Description, Guid? ProjectId);

