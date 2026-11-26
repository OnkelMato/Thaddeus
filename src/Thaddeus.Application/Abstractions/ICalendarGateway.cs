using Thaddeus.Domain;

namespace Thaddeus.Application.Abstractions;

/// <summary>Application-facing port to a user's calendar store.</summary>
public interface ICalendarGateway
{
    Task<IReadOnlyCollection<CalendarEntry>> GetEntriesAsync(string userId, CancellationToken cancellationToken);
    Task AddAppointmentAsync(string userId, CalendarAppointment appointment, CancellationToken cancellationToken);
}

/// <summary>Resolves a calendar API credential to the associated configured user.</summary>
public interface ICalendarAccessTokenValidator
{
    string? FindUserId(string accessToken);
}
