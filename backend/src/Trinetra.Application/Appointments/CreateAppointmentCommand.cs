using FluentValidation;
using MediatR;
using Trinetra.Application.Common;
using Trinetra.Domain;

namespace Trinetra.Application.Appointments;

public sealed record CreateAppointmentCommand(
    string Name,
    string Email,
    string ServiceInterest,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt) : IRequest<AppointmentDto>;

public sealed class CreateAppointmentValidator : AbstractValidator<CreateAppointmentCommand>
{
    public CreateAppointmentValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.ServiceInterest).NotEmpty().MaximumLength(160);
        RuleFor(x => x.StartsAt).GreaterThan(DateTimeOffset.UtcNow);
        RuleFor(x => x.EndsAt).GreaterThan(x => x.StartsAt);
    }
}

public sealed class CreateAppointmentHandler : IRequestHandler<CreateAppointmentCommand, AppointmentDto>
{
    private readonly IRepository<Appointment> repository;
    private readonly IMeetingProvider meetingProvider;
    private readonly INotificationService notificationService;

    public CreateAppointmentHandler(IRepository<Appointment> repository, IMeetingProvider meetingProvider, INotificationService notificationService)
    {
        this.repository = repository;
        this.meetingProvider = meetingProvider;
        this.notificationService = notificationService;
    }

    public async Task<AppointmentDto> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = new Appointment
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            ServiceInterest = request.ServiceInterest.Trim(),
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt,
            Status = AppointmentStatus.Requested
        };

        appointment.MeetingUrl = await meetingProvider.CreateMeetingAsync(appointment, cancellationToken);
        await repository.AddAsync(appointment, cancellationToken);
        await notificationService.SendAppointmentConfirmationAsync(appointment, cancellationToken);

        return new AppointmentDto(appointment.Id, appointment.Name, appointment.Email, appointment.ServiceInterest, appointment.StartsAt, appointment.EndsAt, appointment.Status.ToString(), appointment.MeetingUrl);
    }
}

