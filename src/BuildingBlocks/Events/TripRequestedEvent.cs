namespace BuildingBlocks.Events;

public sealed record TripRequestedEvent(
    Guid TripId,
    Guid PassengerId,
    string PickupLocation,
    string DropoffLocation,
    DateTime CreatedAt,
    string CorrelationId);
