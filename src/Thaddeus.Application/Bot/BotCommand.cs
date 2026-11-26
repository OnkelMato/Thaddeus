namespace Thaddeus.Application.Bot;

public abstract record BotCommand;
public sealed record ListAppointments(DateOnly Date) : BotCommand;
public sealed record AddAppointment(DateOnly Date, TimeOnly? StartTime, string Title, TimeSpan Duration, TimeSpan TravelTime) : BotCommand;
public sealed record SearchAppointments(string SearchTerm) : BotCommand;
