using Thaddeus.Application.Abstractions;
using Thaddeus.Domain;

namespace Thaddeus.Application.Appointments;

/// <summary>Coordinates appointment workflows while leaving persistence to an adapter.</summary>
public sealed class AppointmentUseCases(ICalendarGateway calendarGateway) : IAppointmentUseCases
{
    public async Task<IReadOnlyCollection<CalendarEntry>> GetAppointmentsAsync(string userId, DateOnly date, CancellationToken cancellationToken)
    {
        var from = date.ToDateTime(TimeOnly.MinValue);
        var until = from.AddDays(1);
        return (await calendarGateway.GetEntriesAsync(userId, cancellationToken))
            .Where(entry => entry.Start < until && entry.End > from)
            .OrderBy(entry => entry.Start)
            .ToArray();
    }

    public async Task<IReadOnlyCollection<CalendarEntry>> GetUpcomingAppointmentsAsync(string userId, DateTime from, DateTime until, CancellationToken cancellationToken)
    {
        return (await calendarGateway.GetEntriesAsync(userId, cancellationToken))
            .Where(entry => entry.Start < until && entry.End > from)
            .OrderBy(entry => entry.Start)
            .ToArray();
    }

    public async Task<IReadOnlyCollection<CalendarEntry>> FindAppointmentsAsync(string userId, string searchTerm, DateTime from, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchTerm);
        return (await calendarGateway.GetEntriesAsync(userId, cancellationToken))
            .Where(entry => entry.Start >= from && entry.Title.Contains(searchTerm.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(entry => entry.Start)
            .ToArray();
    }

    public Task AddAppointmentAsync(string userId, CalendarAppointment appointment, CancellationToken cancellationToken) =>
        calendarGateway.AddAppointmentAsync(userId, appointment, cancellationToken);
}
