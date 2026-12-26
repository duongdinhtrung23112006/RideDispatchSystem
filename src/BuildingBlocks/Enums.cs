namespace BuildingBlocks.Contracts;

public enum TripStatus
{
    Requested,
    Matched,
    InProgress,
    Completed,
    Cancelled
}

public enum DriverStatus
{
    Available,
    Busy,
    Offline
}