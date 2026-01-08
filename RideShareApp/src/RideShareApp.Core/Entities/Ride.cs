using RideShareApp.Core.Enums;

namespace RideShareApp.Core.Entities;

/// <summary>
/// Represents a ride/journey created by a driver
/// </summary>
public class Ride : AuditableEntity
{
    /// <summary>
    /// Driver who created the ride
    /// </summary>
    public string DriverId { get; set; } = string.Empty;
    
    /// <summary>
    /// Navigation property to driver
    /// </summary>
    public virtual ApplicationUser Driver { get; set; } = null!;
    
    // Route Information
    
    /// <summary>
    /// Starting location/city
    /// </summary>
    public string Origin { get; set; } = string.Empty;
    
    /// <summary>
    /// Full origin address (optional)
    /// </summary>
    public string? OriginAddress { get; set; }
    
    /// <summary>
    /// Destination location/city
    /// </summary>
    public string Destination { get; set; } = string.Empty;
    
    /// <summary>
    /// Full destination address (optional)
    /// </summary>
    public string? DestinationAddress { get; set; }
    
    // Schedule
    
    /// <summary>
    /// Scheduled departure date and time
    /// </summary>
    public DateTime DepartureTime { get; set; }
    
    /// <summary>
    /// Expected arrival date and time
    /// </summary>
    public DateTime? ArrivalTime { get; set; }
    
    // Pricing & Seats
    
    /// <summary>
    /// Price per seat in the local currency
    /// </summary>
    public decimal Price { get; set; }
    
    /// <summary>
    /// Number of seats currently available
    /// </summary>
    public int SeatsAvailable { get; set; }
    
    /// <summary>
    /// Total number of seats offered
    /// </summary>
    public int TotalSeats { get; set; }
    
    // Additional Details
    
    /// <summary>
    /// Description or notes about the ride
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Current status of the ride
    /// </summary>
    public RideStatus Status { get; set; } = RideStatus.Upcoming;
    
    /// <summary>
    /// Whether bookings are instantly accepted without driver approval
    /// </summary>
    public bool InstantBooking { get; set; }
    
    // Preferences
    
    /// <summary>
    /// Whether smoking is allowed during the ride
    /// </summary>
    public bool SmokingAllowed { get; set; }
    
    /// <summary>
    /// Whether pets are allowed during the ride
    /// </summary>
    public bool PetsAllowed { get; set; }
    
    /// <summary>
    /// Whether luggage is allowed
    /// </summary>
    public bool LuggageAllowed { get; set; } = true;
    
    // Navigation properties
    
    /// <summary>
    /// Bookings for this ride
    /// </summary>
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    
    /// <summary>
    /// Reviews for this ride
    /// </summary>
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    
    // Computed properties
    
    /// <summary>
    /// Number of seats already booked
    /// </summary>
    public int SeatsBooked => TotalSeats - SeatsAvailable;
    
    /// <summary>
    /// Whether the ride is fully booked
    /// </summary>
    public bool IsFull => SeatsAvailable == 0;
    
    /// <summary>
    /// String representation of the ride
    /// </summary>
    public override string ToString() => 
        $"{Origin} → {Destination} ({DepartureTime:yyyy-MM-dd HH:mm})";
}
