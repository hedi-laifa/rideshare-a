using System.ComponentModel.DataAnnotations;

namespace RideShareApp.Core.DTOs;

/// <summary>
/// DTO for car information
/// </summary>
public class CarDto
{
    public int Id { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Color { get; set; }
    public int? Year { get; set; }
    public string? LicensePlate { get; set; }
    public string? CarImage { get; set; }
}

/// <summary>
/// DTO for creating/updating car
/// </summary>
public class CreateCarDto
{
    [Required(ErrorMessage = "Make is required")]
    [StringLength(100)]
    public string Make { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Model is required")]
    [StringLength(100)]
    public string Model { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string? Color { get; set; }
    
    [Range(1900, 2100, ErrorMessage = "Year must be between 1900 and 2100")]
    public int? Year { get; set; }
    
    [StringLength(20)]
    public string? LicensePlate { get; set; }
}
