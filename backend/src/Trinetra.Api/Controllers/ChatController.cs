using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trinetra.Application.Chat;

namespace Trinetra.Api.Controllers;

[ApiController]
[Route("api/v1/chat")]
public sealed class ChatController : ControllerBase
{
    private readonly IMediator mediator;

    public ChatController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpPost("sessions")]
    public IActionResult StartSession([FromBody] StartChatSessionRequest request)
    {
        return Created("/api/v1/chat/sessions", new { sessionId = Guid.NewGuid(), request.VisitorId });
    }

    [HttpPost("sessions/{sessionId:guid}/messages")]
    public async Task<IActionResult> Message(Guid sessionId, [FromBody] ChatMessageRequest request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(new AskChatCommand(sessionId, request.Message), cancellationToken);
        return Ok(response);
    }
}

public sealed record StartChatSessionRequest(string VisitorId);
public sealed record ChatMessageRequest(string Message);

