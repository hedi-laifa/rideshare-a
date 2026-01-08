using System.ComponentModel.DataAnnotations;

namespace RideShareApp.Core.DTOs;

/// <summary>
/// DTO for user registration
/// </summary>
public class UserRegistrationDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
    public string Password { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "First name is required")]
    [StringLength(100, ErrorMessage = "First name cannot exceed 100 characters")]
    public string FirstName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Last name is required")]
    [StringLength(100, ErrorMessage = "Last name cannot exceed 100 characters")]
    public string LastName { get; set; } = string.Empty;
    
    [Phone(ErrorMessage = "Invalid phone number format")]
    public string? PhoneNumber { get; set; }
    
    [StringLength(255, ErrorMessage = "Location cannot exceed 255 characters")]
    public string? Location { get; set; }
}

/// <summary>
/// DTO for user login
/// </summary>
public class UserLoginDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// DTO for login response with token
/// </summary>
public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UserProfileDto User { get; set; } = null!;
}

/// <summary>
/// DTO for user profile (authenticated user's own profile)
/// </summary>
public class UserProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string? Bio { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Location { get; set; }
    public bool IsVerified { get; set; }
    public int RidesGiven { get; set; }
    public int RidesTaken { get; set; }
    public decimal TotalDistance { get; set; }
    public double Rating { get; set; }
    public int ReviewsCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for public user information (visible to other users)
/// </summary>
public class UserPublicDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string? Bio { get; set; }
    public string? Location { get; set; }
    public bool IsVerified { get; set; }
    public double Rating { get; set; }
    public int ReviewsCount { get; set; }
    public DateTime MemberSince { get; set; }
}

/// <summary>
/// DTO for user statistics
/// </summary>
public class UserStatsDto
{
    public int RidesGiven { get; set; }
    public int RidesTaken { get; set; }
    public decimal TotalDistance { get; set; }
    public double Rating { get; set; }
    public int ReviewsCount { get; set; }
    public decimal TotalEarnings { get; set; }
}

/// <summary>
/// DTO for updating user profile
/// </summary>
public class UpdateProfileDto
{
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Bio { get; set; }
    
    [Phone]
    public string? PhoneNumber { get; set; }
    
    [StringLength(255)]
    public string? Location { get; set; }
}
