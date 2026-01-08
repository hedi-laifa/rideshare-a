using RideShareApp.Core.Entities;

namespace RideShareApp.Core.Interfaces;

/// <summary>
/// Repository interface for Review operations
/// </summary>
public interface IReviewRepository : IRepository<Review>
{
    /// <summary>
    /// Get reviews for a specific user (reviewee)
    /// </summary>
    Task<IEnumerable<Review>> GetUserReviewsAsync(string userId);
    
    /// <summary>
    /// Get reviews for a specific ride
    /// </summary>
    Task<IEnumerable<Review>> GetRideReviewsAsync(int rideId);
    
    /// <summary>
    /// Check if a review already exists
    /// </summary>
    Task<bool> ReviewExistsAsync(int rideId, string reviewerId, string revieweeId);
    
    /// <summary>
    /// Get average rating for a user
    /// </summary>
    Task<double> GetAverageRatingAsync(string userId);
}
