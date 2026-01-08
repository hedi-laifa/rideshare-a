using RideShareApp.Core.Enums;

namespace RideShareApp.Core.DTOs;

/// <summary>
/// DTO for notification information
/// </summary>
public class NotificationDto
{
    public int Id { get; set; }
    public string RecipientId { get; set; } = string.Empty;
    public string? SenderId { get; set; }
    public UserPublicDto? Sender { get; set; }
    public NotificationType NotificationType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? RideId { get; set; }
    public int? BookingId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
