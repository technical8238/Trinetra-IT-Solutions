namespace Trinetra.Domain;

public abstract class Entity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class User : Entity
{
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}

public sealed class Role : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public sealed class Permission : Entity
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public sealed class UserRole
{
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = default!;
}

public sealed class RolePermission
{
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = default!;
    public Guid PermissionId { get; set; }
    public Permission Permission { get; set; } = default!;
}

public sealed class RefreshToken : Entity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;
    public string TokenHash { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class ServiceOffering : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public CmsStatus Status { get; set; } = CmsStatus.Published;
}

public sealed class CmsPage : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Locale { get; set; } = "en";
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string JsonContent { get; set; } = "{}";
    public CmsStatus Status { get; set; } = CmsStatus.Draft;
}

public sealed class Category : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}

public sealed class Tag : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}

public sealed class BlogPost : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }
    public string Excerpt { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public DateTimeOffset? PublishedAt { get; set; }
    public CmsStatus Status { get; set; } = CmsStatus.Draft;
    public ICollection<BlogTag> BlogTags { get; set; } = new List<BlogTag>();
}

public sealed class BlogTag
{
    public Guid BlogPostId { get; set; }
    public BlogPost BlogPost { get; set; } = default!;
    public Guid TagId { get; set; }
    public Tag Tag { get; set; } = default!;
}

public sealed class PortfolioItem : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public CmsStatus Status { get; set; } = CmsStatus.Published;
}

public sealed class CaseStudy : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Challenge { get; set; } = string.Empty;
    public string Solution { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public CmsStatus Status { get; set; } = CmsStatus.Published;
}

public sealed class Testimonial : Entity
{
    public string ClientName { get; set; } = string.Empty;
    public string ClientTitle { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Quote { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
}

public sealed class Faq : Entity
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string Locale { get; set; } = "en";
    public bool IsPublished { get; set; } = true;
}

public sealed class Lead : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string Source { get; set; } = "website";
    public string Message { get; set; } = string.Empty;
    public int Score { get; set; }
    public LeadTemperature Temperature { get; set; } = LeadTemperature.Cold;
    public ICollection<LeadScore> LeadScores { get; set; } = new List<LeadScore>();
}

public sealed class LeadScore : Entity
{
    public Guid LeadId { get; set; }
    public Lead Lead { get; set; } = default!;
    public string Activity { get; set; } = string.Empty;
    public int Points { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public sealed class ResourceItem : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Type { get; set; } = "guide";
    public string FileUrl { get; set; } = string.Empty;
    public bool RequiresLeadCapture { get; set; } = true;
    public CmsStatus Status { get; set; } = CmsStatus.Published;
}

public sealed class Whitepaper : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public CmsStatus Status { get; set; } = CmsStatus.Published;
}

public sealed class Download : Entity
{
    public Guid? LeadId { get; set; }
    public Lead? Lead { get; set; }
    public Guid? ResourceItemId { get; set; }
    public ResourceItem? ResourceItem { get; set; }
    public Guid? WhitepaperId { get; set; }
    public Whitepaper? Whitepaper { get; set; }
    public string IpAddress { get; set; } = string.Empty;
}

public sealed class EventItem : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public CmsStatus Status { get; set; } = CmsStatus.Published;
}

public sealed class Webinar : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public DateTimeOffset StartsAt { get; set; }
    public string MeetingProvider { get; set; } = "Zoom";
    public string MeetingUrl { get; set; } = string.Empty;
    public CmsStatus Status { get; set; } = CmsStatus.Published;
}

public sealed class EventRegistration : Entity
{
    public Guid EventItemId { get; set; }
    public EventItem EventItem { get; set; } = default!;
    public Guid? LeadId { get; set; }
    public Lead? Lead { get; set; }
    public string AttendeeName { get; set; } = string.Empty;
    public string AttendeeEmail { get; set; } = string.Empty;
    public bool Attended { get; set; }
}

public sealed class WebinarRegistration : Entity
{
    public Guid WebinarId { get; set; }
    public Webinar Webinar { get; set; } = default!;
    public Guid? LeadId { get; set; }
    public Lead? Lead { get; set; }
    public string AttendeeName { get; set; } = string.Empty;
    public string AttendeeEmail { get; set; } = string.Empty;
    public bool Attended { get; set; }
}

public sealed class Appointment : Entity
{
    public Guid? LeadId { get; set; }
    public Lead? Lead { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ServiceInterest { get; set; } = string.Empty;
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public string MeetingUrl { get; set; } = string.Empty;
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Requested;
}

public sealed class ChatSession : Entity
{
    public Guid? LeadId { get; set; }
    public Lead? Lead { get; set; }
    public string VisitorId { get; set; } = string.Empty;
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}

public sealed class ChatMessage : Entity
{
    public Guid ChatSessionId { get; set; }
    public ChatSession ChatSession { get; set; } = default!;
    public string Sender { get; set; } = "visitor";
    public string Message { get; set; } = string.Empty;
    public int PromptTokens { get; set; }
    public int CompletionTokens { get; set; }
}

public sealed class Client : Entity
{
    public string CompanyName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}

public sealed class Project : Entity
{
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = default!;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Discovery";
    public decimal ProgressPercent { get; set; }
    public DateTimeOffset? DueAt { get; set; }
}

public sealed class ProjectDocument : Entity
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = default!;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
}

public sealed class Invoice : Entity
{
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = default!;
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public DateTimeOffset DueAt { get; set; }
    public bool IsPaid { get; set; }
}

public sealed class SupportTicket : Entity
{
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = default!;
    public Guid? ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
}

public sealed class NewsletterSubscriber : Entity
{
    public string Email { get; set; } = string.Empty;
    public string Locale { get; set; } = "en";
    public bool IsConfirmed { get; set; }
}

public sealed class CrmSyncLog : Entity
{
    public Guid? LeadId { get; set; }
    public Lead? Lead { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string RequestPayload { get; set; } = string.Empty;
    public string ResponsePayload { get; set; } = string.Empty;
    public bool Succeeded { get; set; }
}

public sealed class AuditLog : Entity
{
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
}

