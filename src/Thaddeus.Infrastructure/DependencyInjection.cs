using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Thaddeus.Application.Abstractions;
using Thaddeus.Application.Appointments;
using Thaddeus.Application.Bot;
using Thaddeus.Infrastructure.Calendars;
using Thaddeus.Infrastructure.Configuration;

namespace Thaddeus.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddThaddeusInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CalendarServerOptions>(configuration.GetSection("Bot"));
        services.Configure<List<UserCalendarOptions>>(configuration.GetSection("User"));
        services.AddSingleton<ICalendarGateway, RadicaleCalendarGateway>();
        services.AddSingleton<ICalendarAccessTokenValidator, ConfiguredCalendarAccessTokenValidator>();
        services.AddSingleton<IAppointmentUseCases, AppointmentUseCases>();
        services.AddSingleton<BotCommandParser>();
        services.AddSingleton<BotCommandHandler>();
        return services;
    }
}
