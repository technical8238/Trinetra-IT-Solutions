using Trinetra.Domain;

namespace Trinetra.Application.Common;

public interface IAppDbContext
{
    IQueryable<User> Users { get; }
    IQueryable<ServiceOffering> Services { get; }
    IQueryable<BlogPost> Blogs { get; }
    IQueryable<Lead> Leads { get; }
    IQueryable<Appointment> Appointments { get; }
    IQueryable<ChatSession> ChatSessions { get; }
    IQueryable<Client> Clients { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}

public interface IRepository<T> where T : Entity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<T>> ListAsync(CancellationToken cancellationToken);
    Task AddAsync(T entity, CancellationToken cancellationToken);
    void Update(T entity);
}

public interface IJwtTokenService
{
    string CreateAccessToken(User user, IReadOnlyCollection<string> roles, IReadOnlyCollection<string> permissions);
}

public interface ILeadScoringService
{
    LeadTemperature Classify(int score);
    int ScoreLead(string source, string message, bool hasPhone, bool hasCompany);
}

public interface IChatAssistantService
{
    Task<string> AskAsync(Guid sessionId, string userMessage, CancellationToken cancellationToken);
}

public interface ICrmSyncService
{
    Task SyncLeadAsync(Lead lead, CancellationToken cancellationToken);
}

public interface INotificationService
{
    Task SendLeadNotificationAsync(Lead lead, CancellationToken cancellationToken);
    Task SendAppointmentConfirmationAsync(Appointment appointment, CancellationToken cancellationToken);
}

public interface IMeetingProvider
{
    Task<string> CreateMeetingAsync(Appointment appointment, CancellationToken cancellationToken);
}
