using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trinetra.Application.Content;

namespace Trinetra.Api.Controllers;

[ApiController]
[Route("api/v1/content")]
public sealed class ContentController : ControllerBase
{
    private readonly IMediator mediator;

    public ContentController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpGet("home")]
    public Task<IActionResult> GetHome([FromQuery] string locale = "en", CancellationToken cancellationToken = default)
    {
        return Send(new GetHomePageQuery(locale), cancellationToken);
    }

    [HttpGet("navigation")]
    public IActionResult GetNavigation()
    {
        var items = new[]
        {
            "Home", "About Us", "Services", "Industries", "Technologies", "Portfolio",
            "Case Studies", "Blog", "Careers", "Contact", "Resources", "Client Portal Login"
        };

        return Ok(items);
    }

    private async Task<IActionResult> Send<T>(IRequest<T> request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return Ok(result);
    }
}

