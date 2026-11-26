namespace OnkelMato.Thaddeus.Telegram;

/// <summary>Legacy appointment DTO retained for compatibility with older callers.</summary>
public class Appointment
{
    public DateTime Start { get; set; }

    public DateTime End { get; set; }

    public string Summary { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Calendar { get; set; } = null!;

    public TimeSpan Drive { get; set; } = TimeSpan.Zero;
}
