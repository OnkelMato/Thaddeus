using Thaddeus.Domain;

namespace Thaddeus.Application.Abstractions;

public interface IAppointmentUseCases
{
    Task<IReadOnlyCollection<CalendarEntry>> GetAppointmentsAsync(string userId, DateOnly date, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<CalendarEntry>> GetUpcomingAppointmentsAsync(string userId, DateTime from, DateTime until, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<CalendarEntry>> FindAppointmentsAsync(string userId, string searchTerm, DateTime from, CancellationToken cancellationToken);
    Task AddAppointmentAsync(string userId, CalendarAppointment appointment, CancellationToken cancellationToken);
}
