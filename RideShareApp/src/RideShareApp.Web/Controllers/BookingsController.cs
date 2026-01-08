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
/// Bookings management controller - handles booking requests and approvals
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    
    public BookingsController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Create a new booking request (passenger)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookingDto>> CreateBooking(CreateBookingDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        // Get the ride
        var ride = await _unitOfWork.Rides.GetWithDriverAsync(dto.RideId);
        if (ride == null)
        {
            return NotFound(new { message = "Ride not found" });
        }
        
        // Validate ride is not cancelled or completed
        if (ride.Status == RideStatus.Cancelled || ride.Status == RideStatus.Completed)
        {
            return BadRequest(new { message = "Cannot book a cancelled or completed ride" });
        }
        
        // Check if user is trying to book their own ride
        if (ride.DriverId == userId)
        {
            return BadRequest(new { message = "You cannot book your own ride" });
        }
        
        // Check if user already has a booking for this ride
        var existingBooking = await _unitOfWork.Bookings.HasExistingBookingAsync(dto.RideId, userId);
        if (existingBooking)
        {
            return BadRequest(new { message = "You already have a booking for this ride" });
        }
        
        // Check if enough seats available
        if (ride.SeatsAvailable < dto.Seats)
        {
            return BadRequest(new { message = $"Only {ride.SeatsAvailable} seat(s) available" });
        }
        
        var booking = _mapper.Map<Booking>(dto);
        booking.PassengerId = userId;
        booking.Status = ride.InstantBooking ? BookingStatus.Accepted : BookingStatus.Pending;
        
        await _unitOfWork.Bookings.AddAsync(booking);
        
        // If instant booking, update seats immediately
        if (ride.InstantBooking)
        {
            ride.SeatsAvailable -= dto.Seats;
            _unitOfWork.Rides.Update(ride);
        }
        
        // Create notification for driver
        var notification = new Notification
        {
            RecipientId = ride.DriverId,
            SenderId = userId,
            NotificationType = NotificationType.RideRequest,
            Title = "New Booking Request",
            Message = ride.InstantBooking 
                ? $"Your ride from {ride.Origin} to {ride.Destination} has been booked for {dto.Seats} seat(s)."
                : $"New booking request for {dto.Seats} seat(s) on your ride from {ride.Origin} to {ride.Destination}.",
            RideId = ride.Id,
            CreatedAt = DateTime.UtcNow
        };
        
        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();
        
        // Reload booking with details
        var createdBooking = await _unitOfWork.Bookings.GetDetailedAsync(booking.Id);
        var bookingDto = _mapper.Map<BookingDto>(createdBooking);
        
        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, bookingDto);
    }
    
    /// <summary>
    /// Get booking by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        var booking = await _unitOfWork.Bookings.GetDetailedAsync(id);
        if (booking == null)
        {
            return NotFound(new { message = "Booking not found" });
        }
        
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        // Only passenger or driver can view booking
        if (booking.PassengerId != userId && booking.Ride.DriverId != userId)
        {
            return Forbid();
        }
        
        var bookingDto = _mapper.Map<BookingDto>(booking);
        return Ok(bookingDto);
    }
    
    /// <summary>
    /// Update booking status (accept/decline by driver, cancel by passenger)
    /// </summary>
    [HttpPut("{id}/status")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BookingDto>> UpdateBookingStatus(int id, UpdateBookingStatusDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var booking = await _unitOfWork.Bookings.GetDetailedAsync(id);
        
        if (booking == null)
        {
            return NotFound(new { message = "Booking not found" });
        }
        
        var ride = booking.Ride;
        var oldStatus = booking.Status;
        
        // Validate permissions based on action
        if (dto.Status == BookingStatus.Accepted || dto.Status == BookingStatus.Declined)
        {
            // Only driver can accept/decline
            if (ride.DriverId != userId)
            {
                return Forbid();
            }
            
            if (booking.Status != BookingStatus.Pending)
            {
                return BadRequest(new { message = "Can only accept/decline pending bookings" });
            }
        }
        else if (dto.Status == BookingStatus.Cancelled)
        {
            // Passenger or driver can cancel
            if (booking.PassengerId != userId && ride.DriverId != userId)
            {
                return Forbid();
            }
        }
        
        // Update booking status
        booking.Status = dto.Status;
        booking.UpdatedAt = DateTime.UtcNow;
        
        // Update ride seats based on status change
        if (dto.Status == BookingStatus.Accepted && oldStatus == BookingStatus.Pending)
        {
            if (ride.SeatsAvailable < booking.Seats)
            {
                return BadRequest(new { message = "Not enough seats available" });
            }
            ride.SeatsAvailable -= booking.Seats;
            _unitOfWork.Rides.Update(ride);
        }
        else if (dto.Status == BookingStatus.Cancelled && oldStatus == BookingStatus.Accepted)
        {
            ride.SeatsAvailable += booking.Seats;
            _unitOfWork.Rides.Update(ride);
        }
        
        _unitOfWork.Bookings.Update(booking);
        
        // Create notification
        var notification = new Notification
        {
            RideId = ride.Id,
            BookingId = booking.Id,
            CreatedAt = DateTime.UtcNow
        };
        
        if (dto.Status == BookingStatus.Accepted)
        {
            notification.RecipientId = booking.PassengerId;
            notification.SenderId = ride.DriverId;
            notification.NotificationType = NotificationType.RequestAccepted;
            notification.Title = "Booking Accepted";
            notification.Message = $"Your booking for {booking.Seats} seat(s) from {ride.Origin} to {ride.Destination} has been accepted!";
        }
        else if (dto.Status == BookingStatus.Declined)
        {
            notification.RecipientId = booking.PassengerId;
            notification.SenderId = ride.DriverId;
            notification.NotificationType = NotificationType.RequestDeclined;
            notification.Title = "Booking Declined";
            notification.Message = $"Your booking request for the ride from {ride.Origin} to {ride.Destination} has been declined.";
        }
        else if (dto.Status == BookingStatus.Cancelled)
        {
            notification.RecipientId = userId == booking.PassengerId ? ride.DriverId : booking.PassengerId;
            notification.SenderId = userId;
            notification.NotificationType = NotificationType.BookingCancelled;
            notification.Title = "Booking Cancelled";
            notification.Message = userId == booking.PassengerId
                ? $"A passenger has cancelled their booking for {booking.Seats} seat(s)."
                : $"Your booking for the ride from {ride.Origin} to {ride.Destination} has been cancelled by the driver.";
        }
        
        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();
        
        var updatedBooking = await _unitOfWork.Bookings.GetDetailedAsync(id);
        var bookingDto = _mapper.Map<BookingDto>(updatedBooking);
        
        return Ok(bookingDto);
    }
    
    /// <summary>
    /// Get current user's bookings (passenger)
    /// </summary>
    [HttpGet("my-requests")]
    [ProducesResponseType(typeof(IEnumerable<BookingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetMyBookings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var bookings = await _unitOfWork.Bookings.GetByPassengerIdAsync(userId);
        var bookingDtos = _mapper.Map<List<BookingDto>>(bookings);
        
        return Ok(bookingDtos);
    }
    
    /// <summary>
    /// Get pending booking requests for driver's rides
    /// </summary>
    [HttpGet("pending")]
    [ProducesResponseType(typeof(IEnumerable<BookingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetPendingBookings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var bookings = await _unitOfWork.Bookings.GetPendingBookingsForDriverAsync(userId);
        var bookingDtos = _mapper.Map<List<BookingDto>>(bookings);
        
        return Ok(bookingDtos);
    }
    
    /// <summary>
    /// Cancel a booking (passenger or driver)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var statusDto = new UpdateBookingStatusDto { Status = BookingStatus.Cancelled };
        var result = await UpdateBookingStatus(id, statusDto);
        
        if (result.Result is OkObjectResult)
        {
            return Ok(new { message = "Booking cancelled successfully" });
        }
        
        return result.Result!;
    }
}
