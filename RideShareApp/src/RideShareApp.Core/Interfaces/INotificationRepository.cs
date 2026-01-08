using RideShareApp.Core.Entities;

namespace RideShareApp.Core.Interfaces;

/// <summary>
/// Repository interface for Notification operations
/// </summary>
public interface INotificationRepository : IRepository<Notification>
{
    /// <summary>
    /// Get notifications for a specific user
    /// </summary>
    Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId, int limit = 50);
    
    /// <summary>
    /// Get unread notifications for a user
    /// </summary>
    Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(string userId);
    
    /// <summary>
    /// Get count of unread notifications
    /// </summary>
    Task<int> GetUnreadCountAsync(string userId);
    
    /// <summary>
    /// Mark notification as read
    /// </summary>
    Task MarkAsReadAsync(int notificationId);
    
    /// <summary>
    /// Mark all notifications as read for a user
    /// </summary>
    Task MarkAllAsReadAsync(string userId);
}
