using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Trinetra.Api.Controllers;

[ApiController]
[Authorize(Policy = "admin")]
[Route("api/v1/admin")]
public sealed class AdminController : ControllerBase
{
    [HttpGet("analytics/overview")]
    public IActionResult Overview()
    {
        return Ok(new
        {
            visitors = 12840,
            leads = 486,
            conversionRate = 3.78m,
            downloads = 220,
            webinarRegistrations = 94,
            eventRegistrations = 51
        });
    }

    [HttpGet("leads")]
    public IActionResult Leads()
    {
        return Ok(Array.Empty<object>());
    }

    [HttpGet("appointments")]
    public IActionResult Appointments()
    {
        return Ok(Array.Empty<object>());
    }

    [HttpGet("chat/sessions")]
    public IActionResult ChatSessions()
    {
        return Ok(Array.Empty<object>());
    }
}

