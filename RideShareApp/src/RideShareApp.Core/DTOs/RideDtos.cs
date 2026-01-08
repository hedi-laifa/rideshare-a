using System.ComponentModel.DataAnnotations;
using RideShareApp.Core.Enums;

namespace RideShareApp.Core.DTOs;

/// <summary>
/// DTO for creating a new ride
/// </summary>
public class CreateRideDto
{
    [Required(ErrorMessage = "Origin is required")]
    [StringLength(255)]
    public string Origin { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? OriginAddress { get; set; }
    
    [Required(ErrorMessage = "Destination is required")]
    [StringLength(255)]
    public string Destination { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? DestinationAddress { get; set; }
    
    [Required(ErrorMessage = "Departure time is required")]
    public DateTime DepartureTime { get; set; }
    
    public DateTime? ArrivalTime { get; set; }
    
    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10000")]
    public decimal Price { get; set; }
    
    [Required(ErrorMessage = "Total seats is required")]
    [Range(1, 8, ErrorMessage = "Total seats must be between 1 and 8")]
    public int TotalSeats { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    public bool InstantBooking { get; set; }
    public bool SmokingAllowed { get; set; }
    public bool PetsAllowed { get; set; }
    public bool LuggageAllowed { get; set; } = true;
}

/// <summary>
/// DTO for updating an existing ride
/// </summary>
public class UpdateRideDto
{
    [StringLength(500)]
    public string? OriginAddress { get; set; }
    
    [StringLength(500)]
    public string? DestinationAddress { get; set; }
    
    public DateTime? DepartureTime { get; set; }
    public DateTime? ArrivalTime { get; set; }
    
    [Range(0.01, 10000)]
    public decimal? Price { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    public bool? InstantBooking { get; set; }
    public bool? SmokingAllowed { get; set; }
    public bool? PetsAllowed { get; set; }
    public bool? LuggageAllowed { get; set; }
}

/// <summary>
/// DTO for ride information
/// </summary>
public class RideDto
{
    public int Id { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string? OriginAddress { get; set; }
    public string Destination { get; set; } = string.Empty;
    public string? DestinationAddress { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime? ArrivalTime { get; set; }
    public decimal Price { get; set; }
    public int SeatsAvailable { get; set; }
    public int TotalSeats { get; set; }
    public int SeatsBooked { get; set; }
    public string? Description { get; set; }
    public RideStatus Status { get; set; }
    public bool InstantBooking { get; set; }
    public bool SmokingAllowed { get; set; }
    public bool PetsAllowed { get; set; }
    public bool LuggageAllowed { get; set; }
    public bool IsFull { get; set; }
    public UserPublicDto Driver { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for ride details with bookings
/// </summary>
public class RideDetailsDto : RideDto
{
    public List<BookingDto> Bookings { get; set; } = new();
    public List<ReviewDto> Reviews { get; set; } = new();
}

/// <summary>
/// DTO for searching rides
/// </summary>
public class RideSearchDto
{
    public string? Origin { get; set; }
    public string? Destination { get; set; }
    public DateTime? DepartureDate { get; set; }
    public int? MinSeats { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? InstantBooking { get; set; }
    
    // Pagination
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

/// <summary>
/// DTO for paginated ride results
/// </summary>
public class RideSearchResultDto
{
    public List<RideDto> Rides { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
