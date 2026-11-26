namespace Thaddeus.Infrastructure.Configuration;

public sealed class UserCalendarOptions
{
    public string TelegramUserId { get; set; } = string.Empty;
    public string RadicaleUser { get; set; } = string.Empty;
    public string RadicalePassword { get; set; } = string.Empty;
    public string RadicaleDefaultCalendar { get; set; } = string.Empty;
    public string CalendarPAT { get; set; } = string.Empty;
}

public sealed class CalendarServerOptions
{
    public string RadicaleBaseUrl { get; set; } = string.Empty;
}
