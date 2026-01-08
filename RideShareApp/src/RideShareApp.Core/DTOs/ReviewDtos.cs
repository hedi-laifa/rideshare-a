using System.ComponentModel.DataAnnotations;

namespace RideShareApp.Core.DTOs;

/// <summary>
/// DTO for creating a review
/// </summary>
public class CreateReviewDto
{
    [Required(ErrorMessage = "Ride ID is required")]
    public int RideId { get; set; }
    
    [Required(ErrorMessage = "Reviewee ID is required")]
    public string RevieweeId { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Rating is required")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int Rating { get; set; }
    
    [StringLength(1000)]
    public string? Comment { get; set; }
}

/// <summary>
/// DTO for review information
/// </summary>
public class ReviewDto
{
    public int Id { get; set; }
    public int RideId { get; set; }
    public string ReviewerId { get; set; } = string.Empty;
    public UserPublicDto? Reviewer { get; set; }
    public string RevieweeId { get; set; } = string.Empty;
    public UserPublicDto? Reviewee { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
