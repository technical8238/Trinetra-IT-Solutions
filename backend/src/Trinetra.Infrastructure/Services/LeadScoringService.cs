using Trinetra.Application.Common;
using Trinetra.Domain;

namespace Trinetra.Infrastructure.Services;

public sealed class LeadScoringService : ILeadScoringService
{
    public int ScoreLead(string source, string message, bool hasPhone, bool hasCompany)
    {
        var score = 15;

        if (hasPhone)
        {
            score += 20;
        }

        if (hasCompany)
        {
            score += 20;
        }

        if (message.Contains("enterprise", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("integration", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("urgent", StringComparison.OrdinalIgnoreCase))
        {
            score += 25;
        }

        if (source.Contains("whitepaper", StringComparison.OrdinalIgnoreCase) ||
            source.Contains("webinar", StringComparison.OrdinalIgnoreCase))
        {
            score += 10;
        }

        return Math.Clamp(score, 0, 100);
    }

    public LeadTemperature Classify(int score)
    {
        if (score >= 75)
        {
            return LeadTemperature.Hot;
        }

        if (score >= 40)
        {
            return LeadTemperature.Warm;
        }

        return LeadTemperature.Cold;
    }
}

