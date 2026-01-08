using RideShareApp.Core.Entities;

namespace RideShareApp.Core.Interfaces;

/// <summary>
/// Repository interface for Car operations
/// </summary>
public interface ICarRepository : IRepository<Car>
{
    /// <summary>
    /// Get car by user ID
    /// </summary>
    Task<Car?> GetByUserIdAsync(string userId);
    
    /// <summary>
    /// Check if user has a car
    /// </summary>
    Task<bool> UserHasCarAsync(string userId);
}
