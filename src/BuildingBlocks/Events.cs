namespace BuildingBlocks.Contracts;

public record TripRequestedEvent(
    Guid TripId,
    Guid PassengerId,
    string PickupLocation,
    string DropoffLocation,
    DateTime CreatedAt,
    string CorrelationId
);

public record TripStatusChangedEvent(
    Guid TripId,
    Guid PassengerId,
    Guid? DriverId,
    TripStatus OldStatus,
    TripStatus NewStatus,
    DateTime UpdatedAt,
    string CorrelationId
);