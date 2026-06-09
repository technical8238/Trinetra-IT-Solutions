using Microsoft.EntityFrameworkCore;
using Trinetra.Application.Common;
using Trinetra.Domain;

namespace Trinetra.Persistence;

public sealed class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ServiceOffering> ServiceOfferings => Set<ServiceOffering>();
    public DbSet<CmsPage> CmsPages => Set<CmsPage>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<PortfolioItem> PortfolioItems => Set<PortfolioItem>();
    public DbSet<CaseStudy> CaseStudies => Set<CaseStudy>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<Lead> LeadsSet => Set<Lead>();
    public DbSet<LeadScore> LeadScores => Set<LeadScore>();
    public DbSet<ResourceItem> Resources => Set<ResourceItem>();
    public DbSet<Whitepaper> Whitepapers => Set<Whitepaper>();
    public DbSet<Download> Downloads => Set<Download>();
    public DbSet<EventItem> Events => Set<EventItem>();
    public DbSet<Webinar> Webinars => Set<Webinar>();
    public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();
    public DbSet<WebinarRegistration> WebinarRegistrations => Set<WebinarRegistration>();
    public DbSet<Appointment> AppointmentsSet => Set<Appointment>();
    public DbSet<ChatSession> ChatSessionsSet => Set<ChatSession>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Client> ClientsSet => Set<Client>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectDocument> ProjectDocuments => Set<ProjectDocument>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();
    public DbSet<CrmSyncLog> CrmSyncLogs => Set<CrmSyncLog>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    IQueryable<User> IAppDbContext.Users => Users;
    IQueryable<ServiceOffering> IAppDbContext.Services => ServiceOfferings;
    IQueryable<BlogPost> IAppDbContext.Blogs => BlogPosts;
    IQueryable<Lead> IAppDbContext.Leads => LeadsSet;
    IQueryable<Appointment> IAppDbContext.Appointments => AppointmentsSet;
    IQueryable<ChatSession> IAppDbContext.ChatSessions => ChatSessionsSet;
    IQueryable<Client> IAppDbContext.Clients => ClientsSet;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<UserRole>().HasKey(x => new { x.UserId, x.RoleId });
        modelBuilder.Entity<RolePermission>().HasKey(x => new { x.RoleId, x.PermissionId });
        modelBuilder.Entity<BlogTag>().HasKey(x => new { x.BlogPostId, x.TagId });

        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Role>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Permission>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<ServiceOffering>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<CmsPage>().HasIndex(x => new { x.Locale, x.Slug }).IsUnique();
        modelBuilder.Entity<BlogPost>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<ResourceItem>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<Whitepaper>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<EventItem>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<Webinar>().HasIndex(x => x.Slug).IsUnique();
        modelBuilder.Entity<NewsletterSubscriber>().HasIndex(x => x.Email).IsUnique();

        modelBuilder.Entity<Project>().Property(x => x.ProgressPercent).HasPrecision(5, 2);
        modelBuilder.Entity<Invoice>().Property(x => x.Amount).HasPrecision(18, 2);

        modelBuilder.Entity<ServiceOffering>().HasQueryFilter(x => x.Status != CmsStatus.Archived);
        modelBuilder.Entity<BlogPost>().HasQueryFilter(x => x.Status != CmsStatus.Archived);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
