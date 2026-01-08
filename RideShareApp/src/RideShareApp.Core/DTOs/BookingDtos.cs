using System.ComponentModel.DataAnnotations;
using RideShareApp.Core.Enums;

namespace RideShareApp.Core.DTOs;

/// <summary>
/// DTO for creating a booking
/// </summary>
public class CreateBookingDto
{
    [Required(ErrorMessage = "Ride ID is required")]
    public int RideId { get; set; }
    
    [Required(ErrorMessage = "Number of seats is required")]
    [Range(1, 8, ErrorMessage = "Seats must be between 1 and 8")]
    public int Seats { get; set; } = 1;
    
    [StringLength(1000)]
    public string? Message { get; set; }
}

/// <summary>
/// DTO for booking information
/// </summary>
public class BookingDto
{
    public int Id { get; set; }
    public int RideId { get; set; }
    public RideDto? Ride { get; set; }
    public string PassengerId { get; set; } = string.Empty;
    public UserPublicDto? Passenger { get; set; }
    public int Seats { get; set; }
    public BookingStatus Status { get; set; }
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// DTO for updating booking status
/// </summary>
public class UpdateBookingStatusDto
{
    [Required(ErrorMessage = "Status is required")]
    public BookingStatus Status { get; set; }
}
