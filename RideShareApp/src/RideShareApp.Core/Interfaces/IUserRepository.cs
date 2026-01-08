using RideShareApp.Core.Entities;

namespace RideShareApp.Core.Interfaces;

/// <summary>
/// Repository interface for User operations
/// </summary>
public interface IUserRepository : IRepository<ApplicationUser>
{
    /// <summary>
    /// Get user by email
    /// </summary>
    Task<ApplicationUser?> GetByEmailAsync(string email);
    
    /// <summary>
    /// Get user with car information
    /// </summary>
    Task<ApplicationUser?> GetWithCarAsync(string userId);
    
    /// <summary>
    /// Get user's average rating
    /// </summary>
    Task<double> GetAverageRatingAsync(string userId);
    
    /// <summary>
    /// Get user's total earnings
    /// </summary>
    Task<decimal> GetTotalEarningsAsync(string userId);
    
    /// <summary>
    /// Get user's reviews count
    /// </summary>
    Task<int> GetReviewsCountAsync(string userId);
}
