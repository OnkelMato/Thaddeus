namespace Thaddeus.Domain;

/// <summary>A calendar event represented independently of any calendar provider.</summary>
public sealed record CalendarAppointment
{
    public CalendarAppointment(DateTime start, DateTime end, string title, TimeSpan? travelTime = null)
    {
        if (end <= start) throw new ArgumentException("The appointment end must be after its start.", nameof(end));
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (travelTime is { } value && value < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(travelTime));

        Start = start;
        End = end;
        Title = title.Trim();
        TravelTime = travelTime ?? TimeSpan.Zero;
    }

    public DateTime Start { get; }
    public DateTime End { get; }
    public string Title { get; }
    public TimeSpan TravelTime { get; }
}

/// <summary>An event together with the calendar information used for display.</summary>
public sealed record CalendarEntry(DateTime Start, DateTime End, string Title, string CalendarId, string CalendarName);
