namespace RideShareApp.Core.Entities;

/// <summary>
/// Car information for drivers
/// </summary>
public class Car : AuditableEntity
{
    /// <summary>
    /// Owner of the car (driver)
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    
    /// <summary>
    /// Navigation property to user
    /// </summary>
    public virtual ApplicationUser User { get; set; } = null!;
    
    /// <summary>
    /// Car manufacturer (e.g., Toyota, Honda)
    /// </summary>
    public string Make { get; set; } = string.Empty;
    
    /// <summary>
    /// Car model (e.g., Camry, Civic)
    /// </summary>
    public string Model { get; set; } = string.Empty;
    
    /// <summary>
    /// Car color
    /// </summary>
    public string? Color { get; set; }
    
    /// <summary>
    /// Manufacturing year
    /// </summary>
    public int? Year { get; set; }
    
    /// <summary>
    /// License plate number
    /// </summary>
    public string? LicensePlate { get; set; }
    
    /// <summary>
    /// URL or path to car image
    /// </summary>
    public string? CarImage { get; set; }
    
    /// <summary>
    /// String representation of the car
    /// </summary>
    public override string ToString() => 
        $"{Make} {Model}" + (Year.HasValue ? $" ({Year})" : "");
}
