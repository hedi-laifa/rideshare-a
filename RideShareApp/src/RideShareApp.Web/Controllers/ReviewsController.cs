using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using RideShareApp.Core.DTOs;
using RideShareApp.Core.Entities;
using RideShareApp.Core.Interfaces;
using System.Security.Claims;

namespace RideShareApp.Web.Controllers;

/// <summary>
/// Reviews and ratings controller
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    
    public ReviewsController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Submit a review for a user after a ride
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReviewDto>> CreateReview(CreateReviewDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        // Validate user is not reviewing themselves
        if (dto.RevieweeId == userId)
        {
            return BadRequest(new { message = "You cannot review yourself" });
        }
        
        // Get the ride
        var ride = await _unitOfWork.Rides.GetDetailedAsync(dto.RideId);
        if (ride == null)
        {
            return NotFound(new { message = "Ride not found" });
        }
        
        // Validate user was part of the ride (as driver or accepted passenger)
        var isDriver = ride.DriverId == userId;
        var isPassenger = ride.Bookings.Any(b => 
            b.PassengerId == userId && 
            b.Status == Core.Enums.BookingStatus.Accepted);
        
        if (!isDriver && !isPassenger)
        {
            return BadRequest(new { message = "You must be part of the ride to leave a review" });
        }
        
        // Validate reviewee was part of the ride
        var revieweeIsDriver = ride.DriverId == dto.RevieweeId;
        var revieweeIsPassenger = ride.Bookings.Any(b => 
            b.PassengerId == dto.RevieweeId && 
            b.Status == Core.Enums.BookingStatus.Accepted);
        
        if (!revieweeIsDriver && !revieweeIsPassenger)
        {
            return BadRequest(new { message = "Reviewee was not part of this ride" });
        }
        
        // Check if review already exists
        var existingReview = await _unitOfWork.Reviews.ReviewExistsAsync(
            dto.RideId, userId, dto.RevieweeId);
        
        if (existingReview)
        {
            return BadRequest(new { message = "You have already reviewed this user for this ride" });
        }
        
        var review = _mapper.Map<Review>(dto);
        review.ReviewerId = userId;
        
        await _unitOfWork.Reviews.AddAsync(review);
        
        // Create notification for reviewee
        var notification = new Notification
        {
            RecipientId = dto.RevieweeId,
            SenderId = userId,
            NotificationType = Core.Enums.NotificationType.NewReview,
            Title = "New Review Received",
            Message = $"You received a {dto.Rating}-star review for the ride from {ride.Origin} to {ride.Destination}.",
            RideId = dto.RideId,
            CreatedAt = DateTime.UtcNow
        };
        
        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();
        
        // Get review with full details
        var createdReview = await _unitOfWork.Reviews.SingleOrDefaultAsync(r => r.Id == review.Id);
        var reviewDto = _mapper.Map<ReviewDto>(createdReview);
        
        return CreatedAtAction(nameof(GetUserReviews), new { userId = dto.RevieweeId }, reviewDto);
    }
    
    /// <summary>
    /// Get all reviews for a specific user
    /// </summary>
    [HttpGet("user/{userId}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ReviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetUserReviews(string userId)
    {
        var reviews = await _unitOfWork.Reviews.GetUserReviewsAsync(userId);
        var reviewDtos = _mapper.Map<List<ReviewDto>>(reviews);
        
        return Ok(reviewDtos);
    }
    
    /// <summary>
    /// Get all reviews for a specific ride
    /// </summary>
    [HttpGet("ride/{rideId}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ReviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetRideReviews(int rideId)
    {
        var reviews = await _unitOfWork.Reviews.GetRideReviewsAsync(rideId);
        var reviewDtos = _mapper.Map<List<ReviewDto>>(reviews);
        
        return Ok(reviewDtos);
    }
    
    /// <summary>
    /// Check if current user can review a specific user for a ride
    /// </summary>
    [HttpGet("can-review")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<ActionResult<bool>> CanReview([FromQuery] int rideId, [FromQuery] string revieweeId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        // Check if review already exists
        var exists = await _unitOfWork.Reviews.ReviewExistsAsync(rideId, userId, revieweeId);
        
        return Ok(!exists);
    }
}
