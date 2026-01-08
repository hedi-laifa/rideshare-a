namespace RideShareApp.Core.Entities;

/// <summary>
/// Base entity with audit fields (timestamps)
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    /// <summary>
    /// Timestamp when the entity was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Timestamp when the entity was last updated
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
