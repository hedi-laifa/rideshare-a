using Microsoft.AspNetCore.Identity;

namespace RideShareApp.Core.Entities;

/// <summary>
/// Application user entity extending IdentityUser
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// User's first name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;
    
    /// <summary>
    /// User's last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;
    
    /// <summary>
    /// URL or path to user's avatar image
    /// </summary>
    public string? Avatar { get; set; }
    
    /// <summary>
    /// User biography/description
    /// </summary>
    public string? Bio { get; set; }
    
    /// <summary>
    /// User's location/city
    /// </summary>
    public string? Location { get; set; }
    
    /// <summary>
    /// Indicates if user's email has been verified
    /// </summary>
    public bool IsVerified { get; set; }
    
    /// <summary>
    /// Total number of rides given as a driver
    /// </summary>
    public int RidesGiven { get; set; }
    
    /// <summary>
    /// Total number of rides taken as a passenger
    /// </summary>
    public int RidesTaken { get; set; }
    
    /// <summary>
    /// Total distance traveled in kilometers
    /// </summary>
    public decimal TotalDistance { get; set; }
    
    /// <summary>
    /// Timestamp when user registered
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Timestamp when user profile was last updated
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    
    /// <summary>
    /// Rides created by this user (as driver)
    /// </summary>
    public virtual ICollection<Ride> RidesAsDriver { get; set; } = new List<Ride>();
    
    /// <summary>
    /// Bookings made by this user (as passenger)
    /// </summary>
    public virtual ICollection<Booking> BookingsAsPassenger { get; set; } = new List<Booking>();
    
    /// <summary>
    /// Reviews given by this user
    /// </summary>
    public virtual ICollection<Review> GivenReviews { get; set; } = new List<Review>();
    
    /// <summary>
    /// Reviews received by this user
    /// </summary>
    public virtual ICollection<Review> ReceivedReviews { get; set; } = new List<Review>();
    
    /// <summary>
    /// Notifications received by this user
    /// </summary>
    public virtual ICollection<Notification> NotificationsReceived { get; set; } = new List<Notification>();
    
    /// <summary>
    /// Notifications sent by this user
    /// </summary>
    public virtual ICollection<Notification> NotificationsSent { get; set; } = new List<Notification>();
    
    /// <summary>
    /// User's car information (if driver)
    /// </summary>
    public virtual Car? Car { get; set; }
    
    // Computed properties
    
    /// <summary>
    /// User's full name
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();
}
