# Thaddeus

Thaddeus is a small personal assistant built around a Telegram bot for managing calendar appointments. It connects to Radicale calendars over CalDAV and can add appointments, list events for a date, and search appointments by title. An ASP.NET Core API also provides access to upcoming events, and the repository includes a lightweight CalDAV client library.

## Bot commands

Send one of these messages to the bot:

- `Termine <Datum>` — list appointments for a date, for example `Termine morgen`.
- `Termin <Datum> <Uhrzeit> <Titel>` — add an appointment, for example `Termin 15.8.2024 14:30 Team Meeting`. Times can be written as `14:30` or `14`; appointments default to 30 minutes.
- `Termin <Datum> <Titel>` — add an all-day appointment, for example `Termin 15.8.2024 Geburtstag`.
- `Wann ist <Suchbegriff>` — find upcoming appointments whose title contains the search term, for example `Wann ist Zahnarzt`.

Dates can use `d.M.yyyy`, `d.M` or `d.` formats, or the shortcuts `gestern`, `heute` and `morgen`. Timed appointments can include optional duration and travel time, such as `Termin 15.8.2024 14:30 Team Meeting. Dauer 1h. Fahrt 30min`.

See [SwDesign.md](SwDesign.md) for the architecture, dependency rules, request flows, and design decisions.
