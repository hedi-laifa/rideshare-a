using RideShareApp.Core.Enums;

namespace RideShareApp.Core.Entities;

/// <summary>
/// Represents a booking/request for a ride
/// </summary>
public class Booking : AuditableEntity
{
    /// <summary>
    /// The ride being booked
    /// </summary>
    public int RideId { get; set; }
    
    /// <summary>
    /// Navigation property to ride
    /// </summary>
    public virtual Ride Ride { get; set; } = null!;
    
    /// <summary>
    /// Passenger making the booking
    /// </summary>
    public string PassengerId { get; set; } = string.Empty;
    
    /// <summary>
    /// Navigation property to passenger
    /// </summary>
    public virtual ApplicationUser Passenger { get; set; } = null!;
    
    /// <summary>
    /// Number of seats requested
    /// </summary>
    public int Seats { get; set; } = 1;
    
    /// <summary>
    /// Current status of the booking
    /// </summary>
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    
    /// <summary>
    /// Optional message from passenger to driver
    /// </summary>
    public string? Message { get; set; }
    
    /// <summary>
    /// String representation of the booking
    /// </summary>
    public override string ToString() => 
        $"Booking #{Id} - {Passenger?.Email ?? PassengerId} → {Ride?.ToString() ?? $"Ride #{RideId}"} ({Status})";
}
