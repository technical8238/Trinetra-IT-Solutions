using Trinetra.Application.Common;
using Trinetra.Domain;

namespace Trinetra.Infrastructure.Services;

public sealed class OpenAiChatAssistantService : IChatAssistantService
{
    public Task<string> AskAsync(Guid sessionId, string userMessage, CancellationToken cancellationToken)
    {
        var response = "Thanks for contacting TRINETRA IT SOLUTIONS. Our team can help with custom software, Angular, .NET, cloud, AI, APIs, and enterprise modernization. Please share your email or phone number if you would like a consultation.";
        return Task.FromResult(response);
    }
}

public sealed class CrmSyncService : ICrmSyncService
{
    public Task SyncLeadAsync(Lead lead, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

public sealed class NotificationService : INotificationService
{
    public Task SendLeadNotificationAsync(Lead lead, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public Task SendAppointmentConfirmationAsync(Appointment appointment, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

public sealed class MeetingProvider : IMeetingProvider
{
    public Task<string> CreateMeetingAsync(Appointment appointment, CancellationToken cancellationToken)
    {
        return Task.FromResult($"https://meet.trinetrasolutions.example/{appointment.Id:N}");
    }
}

