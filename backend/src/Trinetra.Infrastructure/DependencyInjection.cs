using Microsoft.Extensions.DependencyInjection;
using Trinetra.Application.Common;
using Trinetra.Infrastructure.Services;

namespace Trinetra.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<ILeadScoringService, LeadScoringService>();
        services.AddScoped<IChatAssistantService, OpenAiChatAssistantService>();
        services.AddScoped<ICrmSyncService, CrmSyncService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IMeetingProvider, MeetingProvider>();
        return services;
    }
}

