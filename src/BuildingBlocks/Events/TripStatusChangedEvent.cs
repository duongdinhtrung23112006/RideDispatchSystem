using BuildingBlocks.Constants;

namespace BuildingBlocks.Events;

public sealed record TripStatusChangedEvent(
    Guid TripId,
    Guid PassengerId,
    Guid? DriverId,
    TripStatus OldStatus,
    TripStatus NewStatus,
    DateTime UpdatedAt,
    string CorrelationId);
