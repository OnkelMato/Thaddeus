using CalDAV.NET;
using Microsoft.Extensions.Options;
using Thaddeus.Application.Abstractions;
using Thaddeus.Domain;
using Thaddeus.Infrastructure.Configuration;

namespace Thaddeus.Infrastructure.Calendars;

/// <summary>Adapts the CalDAV.NET client and configured user accounts to the application calendar port.</summary>
public sealed class RadicaleCalendarGateway(
    IOptionsMonitor<CalendarServerOptions> serverOptions,
    IOptionsMonitor<List<UserCalendarOptions>> users) : ICalendarGateway
{
    public async Task<IReadOnlyCollection<CalendarEntry>> GetEntriesAsync(string userId, CancellationToken cancellationToken)
    {
        var (user, client) = CreateClient(userId);
        var calendars = await client.GetCalendarsAsync().ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return (calendars ?? []).SelectMany(calendar => calendar.Events.Select(entry =>
                new CalendarEntry(entry.Start, entry.End, entry.Summary ?? string.Empty, calendar.Uid,
                    calendar.Uid == user.RadicaleDefaultCalendar ? string.Empty : calendar.DisplayName ?? string.Empty)))
            .ToArray();
    }

    public async Task AddAppointmentAsync(string userId, CalendarAppointment appointment, CancellationToken cancellationToken)
    {
        var (user, client) = CreateClient(userId);
        var calendar = await client.GetCalendarAsync(user.RadicaleDefaultCalendar).ConfigureAwait(false)
                       ?? (await client.GetCalendarsAsync().ConfigureAwait(false))?.FirstOrDefault();
        if (calendar is null) throw new InvalidOperationException("No writable calendar is available for this user.");

        cancellationToken.ThrowIfCancellationRequested();
        if (appointment.TravelTime > TimeSpan.Zero)
            calendar.CreateEvent("Anfahrt", appointment.Start - appointment.TravelTime, appointment.Start);
        calendar.CreateEvent(appointment.Title, appointment.Start, appointment.End);
        await calendar.SaveChangesAsync().ConfigureAwait(false);
    }

    private (UserCalendarOptions User, Client Client) CreateClient(string userId)
    {
        var user = users.CurrentValue.FirstOrDefault(config => config.TelegramUserId == userId)
                   ?? throw new UnauthorizedAccessException("No calendar account is configured for this user.");
        if (!Uri.TryCreate(serverOptions.CurrentValue.RadicaleBaseUrl, UriKind.Absolute, out var serverUri))
            throw new InvalidOperationException("The Radicale server URL is missing or invalid.");
        return (user, new Client(serverUri, user.RadicaleUser, user.RadicalePassword));
    }
}
