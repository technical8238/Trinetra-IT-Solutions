using FluentValidation;
using MediatR;
using Trinetra.Application.Common;
using Trinetra.Domain;

namespace Trinetra.Application.Leads;

public sealed record SubmitConsultationCommand(
    string Name,
    string Email,
    string? Phone,
    string? Company,
    string Message,
    string Source) : IRequest<LeadDto>;

public sealed class SubmitConsultationValidator : AbstractValidator<SubmitConsultationCommand>
{
    public SubmitConsultationValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Phone).MaximumLength(40);
        RuleFor(x => x.Company).MaximumLength(160);
        RuleFor(x => x.Message).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Source).NotEmpty().MaximumLength(80);
    }
}

public sealed class SubmitConsultationHandler : IRequestHandler<SubmitConsultationCommand, LeadDto>
{
    private readonly IRepository<Lead> repository;
    private readonly ILeadScoringService leadScoringService;
    private readonly ICrmSyncService crmSyncService;
    private readonly INotificationService notificationService;

    public SubmitConsultationHandler(
        IRepository<Lead> repository,
        ILeadScoringService leadScoringService,
        ICrmSyncService crmSyncService,
        INotificationService notificationService)
    {
        this.repository = repository;
        this.leadScoringService = leadScoringService;
        this.crmSyncService = crmSyncService;
        this.notificationService = notificationService;
    }

    public async Task<LeadDto> Handle(SubmitConsultationCommand request, CancellationToken cancellationToken)
    {
        var score = leadScoringService.ScoreLead(request.Source, request.Message, !string.IsNullOrWhiteSpace(request.Phone), !string.IsNullOrWhiteSpace(request.Company));

        var lead = new Lead
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = request.Phone?.Trim(),
            Company = request.Company?.Trim(),
            Message = request.Message.Trim(),
            Source = request.Source.Trim(),
            Score = score,
            Temperature = leadScoringService.Classify(score)
        };

        lead.LeadScores.Add(new LeadScore
        {
            Lead = lead,
            Activity = "consultation_request",
            Points = score,
            Notes = "Initial lead score from consultation form."
        });

        await repository.AddAsync(lead, cancellationToken);
        await crmSyncService.SyncLeadAsync(lead, cancellationToken);
        await notificationService.SendLeadNotificationAsync(lead, cancellationToken);

        return new LeadDto(lead.Id, lead.Name, lead.Email, lead.Phone, lead.Company, lead.Score, lead.Temperature.ToString());
    }
}

