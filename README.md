# RideDispatchSystem

RideDispatchSystem is a .NET 10 solution scaffold for a trip-dispatch system.

## Projects

- `BuildingBlocks`: shared events, DTOs, and constants.
- `TripApi`: ASP.NET Core Minimal API.
- `MatchingWorker`: background worker service.
- `NotificationService`: ASP.NET Core SignalR service.

## Build

```powershell
dotnet build RideDispatchSystem.sln
```
