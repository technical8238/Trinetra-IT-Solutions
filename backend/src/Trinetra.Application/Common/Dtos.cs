namespace Trinetra.Application.Common;

public sealed record ServiceDto(Guid Id, string Title, string Slug, string Summary, string Icon);

public sealed record BlogSummaryDto(Guid Id, string Title, string Slug, string Excerpt, string AuthorName, DateTimeOffset? PublishedAt);

public sealed record LeadDto(Guid Id, string Name, string Email, string? Phone, string? Company, int Score, string Temperature);

public sealed record AppointmentDto(Guid Id, string Name, string Email, string ServiceInterest, DateTimeOffset StartsAt, DateTimeOffset EndsAt, string Status, string MeetingUrl);

public sealed record ChatResponseDto(Guid SessionId, string Response);

public sealed record HomePageDto(
    string CompanyName,
    string Tagline,
    IReadOnlyList<ServiceDto> FeaturedServices,
    IReadOnlyList<string> Industries,
    IReadOnlyList<string> Technologies);

