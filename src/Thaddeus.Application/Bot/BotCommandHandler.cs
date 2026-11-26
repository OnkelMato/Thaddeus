using Thaddeus.Application.Abstractions;
using Thaddeus.Domain;

namespace Thaddeus.Application.Bot;

/// <summary>Turns parsed chat commands into use-case calls and human-readable replies.</summary>
public sealed class BotCommandHandler(BotCommandParser parser, IAppointmentUseCases appointments)
{
    public async Task<string?> HandleAsync(string userId, string? text, CancellationToken cancellationToken)
    {
        var command = parser.Parse(text);
        switch (command)
        {
            case ListAppointments list:
                return FormatDay(list.Date, await appointments.GetAppointmentsAsync(userId, list.Date, cancellationToken));
            case SearchAppointments search:
                var found = await appointments.FindAppointmentsAsync(userId, search.SearchTerm, DateTime.Today, cancellationToken);
                return found.Count == 0 ? $"Keine Termine f&uuml;r '{search.SearchTerm}' gefunden" : string.Join('\n', found.Select(FormatSearchEntry));
            case AddAppointment add:
                var start = add.Date.ToDateTime(add.StartTime ?? TimeOnly.MinValue);
                var end = add.StartTime is null ? start.AddDays(1) : start.Add(add.Duration);
                await appointments.AddAppointmentAsync(userId, new CalendarAppointment(start, end, add.Title, add.TravelTime), cancellationToken);
                return $"Termin '{add.Title}' am {start:d.M.yyyy} von {start:HH:mm} bis {end:HH:mm} hinzugef&uuml;gt.";
            default:
                return null;
        }
    }

    private static string FormatDay(DateOnly date, IReadOnlyCollection<CalendarEntry> entries)
    {
        if (entries.Count == 0) return $"Keine Termine f&uuml;r den {date:d.M.yyyy} eingetragen";
        return string.Join('\n', entries.Select(entry => (entry.End - entry.Start) >= TimeSpan.FromHours(23.5)
            ? $"{CalendarLabel(entry)}'{entry.Title}' (ganzt&auml;gig)"
            : $"{CalendarLabel(entry)}{entry.Start:HH:mm} '{entry.Title}' (bis {entry.End:HH:mm})"));
    }

    private static string FormatSearchEntry(CalendarEntry entry) =>
        (entry.End - entry.Start) >= TimeSpan.FromHours(23.5)
            ? $"{CalendarLabel(entry)}am {entry.Start:d.M.yyyy} '{entry.Title}' (ganzt&auml;gig)"
            : $"{CalendarLabel(entry)}am {entry.Start:d.M.yyyy} um {entry.Start:HH:mm} '{entry.Title}' (bis {entry.End:HH:mm})";

    private static string CalendarLabel(CalendarEntry entry) => string.IsNullOrEmpty(entry.CalendarName) ? string.Empty : $"[{entry.CalendarName}] ";
}
