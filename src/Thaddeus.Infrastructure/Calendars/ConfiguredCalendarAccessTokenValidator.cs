using Microsoft.Extensions.Options;
using Thaddeus.Application.Abstractions;
using Thaddeus.Infrastructure.Configuration;

namespace Thaddeus.Infrastructure.Calendars;

public sealed class ConfiguredCalendarAccessTokenValidator(IOptionsMonitor<List<UserCalendarOptions>> users) : ICalendarAccessTokenValidator
{
    public string? FindUserId(string accessToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken)) return null;
        return users.CurrentValue.FirstOrDefault(user =>
            !string.IsNullOrWhiteSpace(user.CalendarPAT) &&
            string.Equals(user.CalendarPAT, accessToken, StringComparison.Ordinal))?.TelegramUserId;
    }
}
