using System.Globalization;
using Thaddeus.Application.Bot;

namespace Thaddeus.Application.Bot;

/// <summary>Parses the small, user-facing German command language used by the bot.</summary>
public sealed class BotCommandParser
{
    public BotCommand? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var input = text.Trim();

        if (input.StartsWith("Wann ist ", StringComparison.OrdinalIgnoreCase))
        {
            var term = input[9..].Trim();
            return string.IsNullOrWhiteSpace(term) ? null : new SearchAppointments(term);
        }

        if (input.StartsWith("Termine ", StringComparison.OrdinalIgnoreCase))
        {
            var dateToken = input[8..].Split(' ', 2, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            return TryParseDate(dateToken, out var date) ? new ListAppointments(date) : null;
        }

        if (!input.StartsWith("Termin ", StringComparison.OrdinalIgnoreCase)) return null;
        var rest = input[7..].Trim();
        var firstSpace = rest.IndexOf(' ');
        if (firstSpace < 0 || !TryParseDate(rest[..firstSpace], out var appointmentDate)) return null;

        var details = rest[(firstSpace + 1)..].Trim();
        var tokens = details.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0) return null;

        var hasTime = TryParseTime(tokens[0], out var startTime);
        var body = hasTime && tokens.Length > 1 ? tokens[1] : details;
        if (hasTime && tokens.Length == 1) return null;

        var optionStart = body.IndexOf('.');
        var title = (optionStart >= 0 ? body[..optionStart] : body).Trim();
        if (string.IsNullOrWhiteSpace(title)) return null;

        var duration = TimeSpan.FromMinutes(30);
        var travel = TimeSpan.Zero;
        if (optionStart >= 0)
        {
            foreach (var option in body[(optionStart + 1)..].Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var parts = option.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (parts.Length != 2) continue;
                if (parts[0].Equals("Dauer", StringComparison.OrdinalIgnoreCase) && TryParseDuration(parts[1], out var parsedDuration)) duration = parsedDuration;
                if (parts[0].Equals("Fahrt", StringComparison.OrdinalIgnoreCase) && TryParseDuration(parts[1], out var parsedTravel)) travel = parsedTravel;
            }
        }

        return new AddAppointment(appointmentDate, hasTime ? startTime : null, title, hasTime ? duration : TimeSpan.FromDays(1), travel);
    }

    private static bool TryParseDate(string? value, out DateOnly date)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        date = default;
        if (value is null) return false;
        switch (value.ToLowerInvariant())
        {
            case "gestern": date = today.AddDays(-1); return true;
            case "heute": date = today; return true;
            case "morgen": date = today.AddDays(1); return true;
        }

        var components = value.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (components.Length is < 1 or > 3 || components.Any(component => !int.TryParse(component, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
            return false;

        var day = int.Parse(components[0], CultureInfo.InvariantCulture);
        var month = components.Length >= 2 ? int.Parse(components[1], CultureInfo.InvariantCulture) : today.Month;
        var year = components.Length == 3 ? int.Parse(components[2], CultureInfo.InvariantCulture) : today.Year;
        try
        {
            date = new DateOnly(year, month, day);
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }
    }

    private static bool TryParseTime(string value, out TimeOnly time) =>
        TimeOnly.TryParseExact(value.TrimEnd(',', '.'), ["H:mm", "HH:mm", "H", "HH"], CultureInfo.InvariantCulture, DateTimeStyles.None, out time);

    private static bool TryParseDuration(string value, out TimeSpan duration)
    {
        value = value.Trim().ToLowerInvariant();
        if (value.EndsWith("min", StringComparison.Ordinal) && int.TryParse(value[..^3].Trim(), out var minutes))
        {
            duration = TimeSpan.FromMinutes(minutes);
            return minutes > 0;
        }
        if (value.EndsWith('h') && int.TryParse(value[..^1].Trim(), out var hours))
        {
            duration = TimeSpan.FromHours(hours);
            return hours > 0;
        }
        duration = default;
        return false;
    }
}
