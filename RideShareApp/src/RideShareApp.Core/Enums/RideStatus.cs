namespace RideShareApp.Core.Enums;

/// <summary>
/// Represents the status of a ride
/// </summary>
public enum RideStatus
{
    /// <summary>
    /// Ride is scheduled but hasn't started yet
    /// </summary>
    Upcoming,
    
    /// <summary>
    /// Ride is currently in progress
    /// </summary>
    InProgress,
    
    /// <summary>
    /// Ride has been completed
    /// </summary>
    Completed,
    
    /// <summary>
    /// Ride has been cancelled
    /// </summary>
    Cancelled
}
