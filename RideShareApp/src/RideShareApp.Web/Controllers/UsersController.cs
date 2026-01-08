using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideShareApp.Core.DTOs;
using RideShareApp.Core.Interfaces;
using System.Security.Claims;

namespace RideShareApp.Web.Controllers;

/// <summary>
/// User profile and information controller
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    
    public UsersController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserPublicDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserPublicDto>> GetUser(string id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(int.Parse(id));
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }
        
        var rating = await _unitOfWork.Users.GetAverageRatingAsync(id);
        var reviewsCount = await _unitOfWork.Users.GetReviewsCountAsync(id);
        
        var userDto = new UserPublicDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            Avatar = user.Avatar,
            Bio = user.Bio,
            Location = user.Location,
            IsVerified = user.IsVerified,
            Rating = rating,
            ReviewsCount = reviewsCount,
            MemberSince = user.CreatedAt
        };
        
        return Ok(userDto);
    }
    
    /// <summary>
    /// Get user statistics
    /// </summary>
    [HttpGet("{id}/stats")]
    [ProducesResponseType(typeof(UserStatsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserStatsDto>> GetUserStats(string id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(int.Parse(id));
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }
        
        var rating = await _unitOfWork.Users.GetAverageRatingAsync(id);
        var reviewsCount = await _unitOfWork.Users.GetReviewsCountAsync(id);
        var earnings = await _unitOfWork.Users.GetTotalEarningsAsync(id);
        
        var stats = new UserStatsDto
        {
            RidesGiven = user.RidesGiven,
            RidesTaken = user.RidesTaken,
            TotalDistance = user.TotalDistance,
            Rating = rating,
            ReviewsCount = reviewsCount,
            TotalEarnings = earnings
        };
        
        return Ok(stats);
    }
    
    /// <summary>
    /// Update current user profile
    /// </summary>
    [Authorize]
    [HttpPut("profile")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(UpdateProfileDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var user = await _unitOfWork.Users.GetByIdAsync(int.Parse(userId));
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }
        
        // Update user properties
        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Bio = dto.Bio;
        user.PhoneNumber = dto.PhoneNumber;
        user.Location = dto.Location;
        user.UpdatedAt = DateTime.UtcNow;
        
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();
        
        var rating = await _unitOfWork.Users.GetAverageRatingAsync(userId);
        var reviewsCount = await _unitOfWork.Users.GetReviewsCountAsync(userId);
        
        var userProfile = new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            Avatar = user.Avatar,
            Bio = user.Bio,
            PhoneNumber = user.PhoneNumber,
            Location = user.Location,
            IsVerified = user.IsVerified,
            RidesGiven = user.RidesGiven,
            RidesTaken = user.RidesTaken,
            TotalDistance = user.TotalDistance,
            Rating = rating,
            ReviewsCount = reviewsCount,
            CreatedAt = user.CreatedAt
        };
        
        return Ok(userProfile);
    }
}
