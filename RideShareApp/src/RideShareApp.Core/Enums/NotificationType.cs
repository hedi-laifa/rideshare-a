namespace RideShareApp.Core.Enums;

/// <summary>
/// Types of notifications that can be sent to users
/// </summary>
public enum NotificationType
{
    /// <summary>
    /// A passenger has requested to book a ride
    /// </summary>
    RideRequest,
    
    /// <summary>
    /// A driver has accepted a booking request
    /// </summary>
    RequestAccepted,
    
    /// <summary>
    /// A driver has declined a booking request
    /// </summary>
    RequestDeclined,
    
    /// <summary>
    /// A ride has been cancelled by the driver
    /// </summary>
    RideCancelled,
    
    /// <summary>
    /// A booking has been cancelled by the passenger
    /// </summary>
    BookingCancelled,
    
    /// <summary>
    /// A new review has been received
    /// </summary>
    NewReview
}
