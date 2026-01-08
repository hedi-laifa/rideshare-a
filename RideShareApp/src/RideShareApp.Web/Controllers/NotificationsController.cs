using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using RideShareApp.Core.DTOs;
using RideShareApp.Core.Interfaces;
using System.Security.Claims;

namespace RideShareApp.Web.Controllers;

/// <summary>
/// Notifications management controller
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    
    public NotificationsController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Get all notifications for current user
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<NotificationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetNotifications([FromQuery] int limit = 50)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var notifications = await _unitOfWork.Notifications.GetUserNotificationsAsync(userId, limit);
        var notificationDtos = _mapper.Map<List<NotificationDto>>(notifications);
        
        return Ok(notificationDtos);
    }
    
    /// <summary>
    /// Get unread notifications
    /// </summary>
    [HttpGet("unread")]
    [ProducesResponseType(typeof(IEnumerable<NotificationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetUnreadNotifications()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var notifications = await _unitOfWork.Notifications.GetUnreadNotificationsAsync(userId);
        var notificationDtos = _mapper.Map<List<NotificationDto>>(notifications);
        
        return Ok(notificationDtos);
    }
    
    /// <summary>
    /// Get count of unread notifications
    /// </summary>
    [HttpGet("unread-count")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<ActionResult<int>> GetUnreadCount()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var count = await _unitOfWork.Notifications.GetUnreadCountAsync(userId);
        return Ok(count);
    }
    
    /// <summary>
    /// Mark a notification as read
    /// </summary>
    [HttpPut("{id}/read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var notification = await _unitOfWork.Notifications.GetByIdAsync(id);
        
        if (notification == null)
        {
            return NotFound(new { message = "Notification not found" });
        }
        
        if (notification.RecipientId != userId)
        {
            return Forbid();
        }
        
        await _unitOfWork.Notifications.MarkAsReadAsync(id);
        await _unitOfWork.SaveChangesAsync();
        
        return Ok(new { message = "Notification marked as read" });
    }
    
    /// <summary>
    /// Mark all notifications as read for current user
    /// </summary>
    [HttpPut("read-all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        await _unitOfWork.Notifications.MarkAllAsReadAsync(userId);
        await _unitOfWork.SaveChangesAsync();
        
        return Ok(new { message = "All notifications marked as read" });
    }
}
