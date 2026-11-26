using Microsoft.AspNetCore.Mvc;
using Thaddeus.Application.Abstractions;

namespace OnkelMato.Thaddeus.Telegram.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class AppointmentController(
    ICalendarAccessTokenValidator accessTokenValidator,
    IAppointmentUseCases appointments) : ControllerBase
{
    /// <summary>Returns calendar events occurring in the next forty days for the supplied personal access token.</summary>
    [HttpGet(Name = "GetAppointments")]
    [ProducesResponseType(typeof(IEnumerable<AppointmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<AppointmentResponse>>> Get([FromQuery] string? pat, CancellationToken cancellationToken)
    {
        var userId = pat is null ? null : accessTokenValidator.FindUserId(pat);
        if (userId is null) return Unauthorized();

        var now = DateTime.Now;
        var entries = await appointments.GetUpcomingAppointmentsAsync(userId, now, now.AddDays(40), cancellationToken);
        return Ok(entries.Select(entry => new AppointmentResponse(entry.Start, entry.End, entry.Title, entry.CalendarName)));
    }
}

public sealed record AppointmentResponse(DateTime Start, DateTime End, string Title, string Calendar);
