using RideShareApp.Core.Enums;

namespace RideShareApp.Core.Entities;

/// <summary>
/// Represents a notification sent to a user
/// </summary>
public class Notification : AuditableEntity
{
    /// <summary>
    /// User receiving the notification
    /// </summary>
    public string RecipientId { get; set; } = string.Empty;
    
    /// <summary>
    /// Navigation property to recipient
    /// </summary>
    public virtual ApplicationUser Recipient { get; set; } = null!;
    
    /// <summary>
    /// User who triggered the notification (optional)
    /// </summary>
    public string? SenderId { get; set; }
    
    /// <summary>
    /// Navigation property to sender
    /// </summary>
    public virtual ApplicationUser? Sender { get; set; }
    
    /// <summary>
    /// Type of notification
    /// </summary>
    public NotificationType NotificationType { get; set; }
    
    /// <summary>
    /// Notification title
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Notification message/content
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Related ride (optional)
    /// </summary>
    public int? RideId { get; set; }
    
    /// <summary>
    /// Navigation property to ride
    /// </summary>
    public virtual Ride? Ride { get; set; }
    
    /// <summary>
    /// Related booking (optional)
    /// </summary>
    public int? BookingId { get; set; }
    
    /// <summary>
    /// Navigation property to booking
    /// </summary>
    public virtual Booking? Booking { get; set; }
    
    /// <summary>
    /// Whether the notification has been read
    /// </summary>
    public bool IsRead { get; set; }
    
    /// <summary>
    /// Timestamp when notification was read
    /// </summary>
    public DateTime? ReadAt { get; set; }
    
    /// <summary>
    /// Mark notification as read
    /// </summary>
    public void MarkAsRead()
    {
        if (!IsRead)
        {
            IsRead = true;
            ReadAt = DateTime.UtcNow;
        }
    }
    
    /// <summary>
    /// String representation of the notification
    /// </summary>
    public override string ToString() => 
        $"{NotificationType} for {Recipient?.Email ?? RecipientId}";
}
