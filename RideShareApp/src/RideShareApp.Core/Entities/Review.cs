using System.ComponentModel.DataAnnotations;

namespace RideShareApp.Core.Entities;

/// <summary>
/// Represents a review/rating for a user after a ride
/// </summary>
public class Review : AuditableEntity
{
    /// <summary>
    /// The ride this review is for
    /// </summary>
    public int RideId { get; set; }
    
    /// <summary>
    /// Navigation property to ride
    /// </summary>
    public virtual Ride Ride { get; set; } = null!;
    
    /// <summary>
    /// User giving the review
    /// </summary>
    public string ReviewerId { get; set; } = string.Empty;
    
    /// <summary>
    /// Navigation property to reviewer
    /// </summary>
    public virtual ApplicationUser Reviewer { get; set; } = null!;
    
    /// <summary>
    /// User receiving the review
    /// </summary>
    public string RevieweeId { get; set; } = string.Empty;
    
    /// <summary>
    /// Navigation property to reviewee
    /// </summary>
    public virtual ApplicationUser Reviewee { get; set; } = null!;
    
    /// <summary>
    /// Rating from 1 to 5 stars
    /// </summary>
    [Range(1, 5)]
    public int Rating { get; set; }
    
    /// <summary>
    /// Optional comment/feedback
    /// </summary>
    public string? Comment { get; set; }
    
    /// <summary>
    /// String representation of the review
    /// </summary>
    public override string ToString() => 
        $"{Reviewer?.Email ?? ReviewerId} → {Reviewee?.Email ?? RevieweeId} ({Rating}⭐)";
}
