# Software Design

## Architecture

Thaddeus follows Clean Architecture. Source code dependencies point inward: delivery and infrastructure details depend on application contracts, while the domain remains independent of all other projects.

```text
Telegram / HTTP presentation
          |            \
          v             v
      Application ----> Domain
          ^
          |
  Infrastructure adapters
```

| Project | Responsibility | Depends on |
| --- | --- | --- |
| `Thaddeus.Domain` | Calendar appointment model and invariants | None |
| `Thaddeus.Application` | Appointment use cases, bot command parsing/handling, and ports | Domain |
| `Thaddeus.Infrastructure` | Radicale/CalDAV implementation, user configuration, and access-token validation | Application, Domain, `CalDAV.NET` |
| `OnkelMato.Thaddeus.Telegram` | ASP.NET Core API and Telegram hosted service | Application, Infrastructure |
| `CalDAV.NET` | CalDAV protocol client | Ical.Net |

The API controller and Telegram hosted service are delivery adapters. Both call application interfaces/use cases; neither contains calendar persistence logic. The infrastructure project implements `ICalendarGateway`, which keeps CalDAV types out of the application and domain projects.

## Request flows

### Telegram

1. `TelegramBotHostedService` receives a Telegram text update.
2. `BotCommandHandler` asks `BotCommandParser` to turn the text into a command record.
3. The handler calls `IAppointmentUseCases` and formats the reply.
4. `AppointmentUseCases` coordinates the request through `ICalendarGateway`.
5. `RadicaleCalendarGateway` maps the request to the CalDAV client and returns provider-neutral calendar entries.

### HTTP

1. `AppointmentController` receives `GET /Appointment?pat=...`.
2. `ICalendarAccessTokenValidator` maps the personal token to a configured user. Invalid tokens receive HTTP 401.
3. The controller asks `IAppointmentUseCases` for events over the next 40 days and maps them to the HTTP response shape.

## Design principles and patterns

- **Dependency inversion:** Application code depends on `ICalendarGateway` and `ICalendarAccessTokenValidator`; the Radicale adapter implements those ports.
- **Single responsibility:** HTTP routing, Telegram transport, use-case coordination, command parsing, and CalDAV protocol work live in separate components.
- **Adapter pattern:** `RadicaleCalendarGateway` adapts the provider client to the application's calendar contract. The API and Telegram worker adapt their transports to application calls.
- **Command pattern:** Telegram input is represented by `ListAppointments`, `AddAppointment`, or `SearchAppointments` records before it is handled.
- **Constructor injection:** Dependencies and configuration are supplied through .NET dependency injection and options.
- **Domain invariants:** `CalendarAppointment` validates its title, interval, and travel time at construction.

## Adding a feature

1. Add or refine a provider-neutral model in `Thaddeus.Domain` if the business concept needs an invariant.
2. Define the use case and any required port in `Thaddeus.Application`.
3. Implement external I/O in `Thaddeus.Infrastructure` and register it in `DependencyInjection.AddThaddeusInfrastructure`.
4. Expose the feature through the API or Telegram adapter, keeping transport-specific types at that boundary.

## Compatibility and operational notes

`OnkelMato.Thaddeus.Telegram/Compatibility` retains the previous message converter and request types for the existing converter tests and callers. The running bot uses the new application parser and handler. New code should use `Thaddeus.Application.Bot` and `Thaddeus.Domain` instead.

The CalDAV library's HTTP client is now instance-scoped, so separate user clients do not overwrite one another's authentication settings. Its current API does not accept cancellation tokens; the gateway checks cancellation after CalDAV reads and before writes. User credentials and PAT values are bound from the `User` configuration section; keep real values in secrets or environment configuration rather than source control.
