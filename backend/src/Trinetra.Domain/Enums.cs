namespace Trinetra.Domain;

public enum LeadTemperature
{
    Cold = 0,
    Warm = 1,
    Hot = 2
}

public enum AppointmentStatus
{
    Requested = 0,
    Confirmed = 1,
    Rescheduled = 2,
    Cancelled = 3,
    Completed = 4
}

public enum TicketStatus
{
    Open = 0,
    InProgress = 1,
    WaitingForClient = 2,
    Resolved = 3,
    Closed = 4
}

public enum CmsStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

