using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using RideShareApp.Core.DTOs;
using RideShareApp.Core.Entities;
using RideShareApp.Core.Enums;
using RideShareApp.Core.Interfaces;
using System.Security.Claims;

namespace RideShareApp.Web.Controllers;

/// <summary>
/// Rides management controller - handles ride CRUD operations
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class RidesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    
    public RidesController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Search for available rides with filters
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(RideSearchResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RideSearchResultDto>> SearchRides([FromQuery] RideSearchDto searchDto)
    {
        var (rides, totalCount) = await _unitOfWork.Rides.SearchRidesAsync(
            searchDto.Origin,
            searchDto.Destination,
            searchDto.DepartureDate,
            searchDto.MinSeats,
            searchDto.MaxPrice,
            searchDto.InstantBooking,
            searchDto.Page,
            searchDto.PageSize
        );
        
        var rideDtos = rides.Select(ride => MapRideToDto(ride)).ToList();
        
        var result = new RideSearchResultDto
        {
            Rides = rideDtos,
            TotalCount = totalCount,
            Page = searchDto.Page,
            PageSize = searchDto.PageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)searchDto.PageSize)
        };
        
        return Ok(result);
    }
    
    /// <summary>
    /// Get ride details by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RideDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RideDetailsDto>> GetRide(int id)
    {
        var ride = await _unitOfWork.Rides.GetDetailedAsync(id);
        if (ride == null)
        {
            return NotFound(new { message = "Ride not found" });
        }
        
        var rideDto = _mapper.Map<RideDetailsDto>(ride);
        
        // Calculate driver rating
        var driverRating = await _unitOfWork.Users.GetAverageRatingAsync(ride.DriverId);
        rideDto.Driver.Rating = driverRating;
        rideDto.Driver.ReviewsCount = await _unitOfWork.Users.GetReviewsCountAsync(ride.DriverId);
        
        return Ok(rideDto);
    }
    
    /// <summary>
    /// Create a new ride (driver only)
    /// </summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(RideDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RideDto>> CreateRide(CreateRideDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        // Validate departure time is in the future
        if (dto.DepartureTime <= DateTime.UtcNow)
        {
            return BadRequest(new { message = "Departure time must be in the future" });
        }
        
        var ride = _mapper.Map<Ride>(dto);
        ride.DriverId = userId;
        ride.SeatsAvailable = dto.TotalSeats;
        ride.Status = RideStatus.Upcoming;
        
        await _unitOfWork.Rides.AddAsync(ride);
        await _unitOfWork.SaveChangesAsync();
        
        // Get ride with driver details
        var createdRide = await _unitOfWork.Rides.GetWithDriverAsync(ride.Id);
        var rideDto = MapRideToDto(createdRide!);
        
        return CreatedAtAction(nameof(GetRide), new { id = ride.Id }, rideDto);
    }
    
    /// <summary>
    /// Update ride details (driver only)
    /// </summary>
    [Authorize]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(RideDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RideDto>> UpdateRide(int id, UpdateRideDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var ride = await _unitOfWork.Rides.GetByIdAsync(id);
        
        if (ride == null)
        {
            return NotFound(new { message = "Ride not found" });
        }
        
        if (ride.DriverId != userId)
        {
            return Forbid();
        }
        
        // Update only provided fields
        if (!string.IsNullOrEmpty(dto.OriginAddress))
            ride.OriginAddress = dto.OriginAddress;
        
        if (!string.IsNullOrEmpty(dto.DestinationAddress))
            ride.DestinationAddress = dto.DestinationAddress;
        
        if (dto.DepartureTime.HasValue)
            ride.DepartureTime = dto.DepartureTime.Value;
        
        if (dto.ArrivalTime.HasValue)
            ride.ArrivalTime = dto.ArrivalTime.Value;
        
        if (dto.Price.HasValue)
            ride.Price = dto.Price.Value;
        
        if (!string.IsNullOrEmpty(dto.Description))
            ride.Description = dto.Description;
        
        if (dto.InstantBooking.HasValue)
            ride.InstantBooking = dto.InstantBooking.Value;
        
        if (dto.SmokingAllowed.HasValue)
            ride.SmokingAllowed = dto.SmokingAllowed.Value;
        
        if (dto.PetsAllowed.HasValue)
            ride.PetsAllowed = dto.PetsAllowed.Value;
        
        if (dto.LuggageAllowed.HasValue)
            ride.LuggageAllowed = dto.LuggageAllowed.Value;
        
        ride.UpdatedAt = DateTime.UtcNow;
        
        _unitOfWork.Rides.Update(ride);
        await _unitOfWork.SaveChangesAsync();
        
        var updatedRide = await _unitOfWork.Rides.GetWithDriverAsync(id);
        var rideDto = MapRideToDto(updatedRide!);
        
        return Ok(rideDto);
    }
    
    /// <summary>
    /// Cancel a ride (driver only)
    /// </summary>
    [Authorize]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelRide(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var ride = await _unitOfWork.Rides.GetByIdAsync(id);
        
        if (ride == null)
        {
            return NotFound(new { message = "Ride not found" });
        }
        
        if (ride.DriverId != userId)
        {
            return Forbid();
        }
        
        if (ride.Status == RideStatus.Completed || ride.Status == RideStatus.InProgress)
        {
            return BadRequest(new { message = "Cannot cancel a completed or in-progress ride" });
        }
        
        ride.Status = RideStatus.Cancelled;
        ride.UpdatedAt = DateTime.UtcNow;
        
        _unitOfWork.Rides.Update(ride);
        
        // Get all accepted bookings for this ride
        var bookings = await _unitOfWork.Bookings.GetAcceptedBookingsForRideAsync(id);
        
        // Create notifications for all passengers
        foreach (var booking in bookings)
        {
            var notification = new Notification
            {
                RecipientId = booking.PassengerId,
                SenderId = userId,
                NotificationType = NotificationType.RideCancelled,
                Title = "Ride Cancelled",
                Message = $"The ride from {ride.Origin} to {ride.Destination} on {ride.DepartureTime:MMM dd, yyyy} has been cancelled by the driver.",
                RideId = id,
                BookingId = booking.Id,
                CreatedAt = DateTime.UtcNow
            };
            
            await _unitOfWork.Notifications.AddAsync(notification);
        }
        
        await _unitOfWork.SaveChangesAsync();
        
        return Ok(new { message = "Ride cancelled successfully" });
    }
    
    /// <summary>
    /// Get rides created by current user (driver)
    /// </summary>
    [Authorize]
    [HttpGet("my-rides")]
    [ProducesResponseType(typeof(IEnumerable<RideDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RideDto>>> GetMyRides()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var rides = await _unitOfWork.Rides.GetByDriverIdAsync(userId);
        var rideDtos = rides.Select(ride => MapRideToDto(ride)).ToList();
        
        return Ok(rideDtos);
    }
    
    /// <summary>
    /// Get bookings for a specific ride (driver only)
    /// </summary>
    [Authorize]
    [HttpGet("{id}/bookings")]
    [ProducesResponseType(typeof(IEnumerable<BookingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetRideBookings(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var ride = await _unitOfWork.Rides.GetByIdAsync(id);
        
        if (ride == null)
        {
            return NotFound(new { message = "Ride not found" });
        }
        
        if (ride.DriverId != userId)
        {
            return Forbid();
        }
        
        var bookings = await _unitOfWork.Bookings.GetByRideIdAsync(id);
        var bookingDtos = _mapper.Map<List<BookingDto>>(bookings);
        
        return Ok(bookingDtos);
    }
    
    // Helper method to map ride to DTO with driver info
    private RideDto MapRideToDto(Ride ride)
    {
        var rideDto = _mapper.Map<RideDto>(ride);
        
        // Map driver info
        if (ride.Driver != null)
        {
            rideDto.Driver = _mapper.Map<UserPublicDto>(ride.Driver);
        }
        
        return rideDto;
    }
}
