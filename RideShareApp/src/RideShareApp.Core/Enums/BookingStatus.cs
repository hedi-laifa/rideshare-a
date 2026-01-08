namespace RideShareApp.Core.Enums;

/// <summary>
/// Represents the status of a booking request
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Booking request is pending driver approval
    /// </summary>
    Pending,
    
    /// <summary>
    /// Booking request has been accepted by driver
    /// </summary>
    Accepted,
    
    /// <summary>
    /// Booking request has been declined by driver
    /// </summary>
    Declined,
    
    /// <summary>
    /// Booking has been cancelled (by passenger or driver)
    /// </summary>
    Cancelled
}
