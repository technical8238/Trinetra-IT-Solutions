using FluentValidation;
using MediatR;
using Trinetra.Application.Common;

namespace Trinetra.Application.Chat;

public sealed record AskChatCommand(Guid SessionId, string Message) : IRequest<ChatResponseDto>;

public sealed class AskChatValidator : AbstractValidator<AskChatCommand>
{
    public AskChatValidator()
    {
        RuleFor(x => x.SessionId).NotEmpty();
        RuleFor(x => x.Message).NotEmpty().MaximumLength(2000);
    }
}

public sealed class AskChatHandler : IRequestHandler<AskChatCommand, ChatResponseDto>
{
    private readonly IChatAssistantService chatAssistantService;

    public AskChatHandler(IChatAssistantService chatAssistantService)
    {
        this.chatAssistantService = chatAssistantService;
    }

    public async Task<ChatResponseDto> Handle(AskChatCommand request, CancellationToken cancellationToken)
    {
        var response = await chatAssistantService.AskAsync(request.SessionId, request.Message, cancellationToken);
        return new ChatResponseDto(request.SessionId, response);
    }
}

