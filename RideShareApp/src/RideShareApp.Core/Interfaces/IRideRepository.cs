using RideShareApp.Core.Entities;
using RideShareApp.Core.Enums;

namespace RideShareApp.Core.Interfaces;

/// <summary>
/// Repository interface for Ride operations
/// </summary>
public interface IRideRepository : IRepository<Ride>
{
    /// <summary>
    /// Get ride with driver information
    /// </summary>
    Task<Ride?> GetWithDriverAsync(int rideId);
    
    /// <summary>
    /// Get ride with all related data (driver, bookings, reviews)
    /// </summary>
    Task<Ride?> GetDetailedAsync(int rideId);
    
    /// <summary>
    /// Search rides with filters
    /// </summary>
    Task<(IEnumerable<Ride> Rides, int TotalCount)> SearchRidesAsync(
        string? origin,
        string? destination,
        DateTime? departureDate,
        int? minSeats,
        decimal? maxPrice,
        bool? instantBooking,
        int page,
        int pageSize);
    
    /// <summary>
    /// Get rides by driver ID
    /// </summary>
    Task<IEnumerable<Ride>> GetByDriverIdAsync(string driverId);
    
    /// <summary>
    /// Get upcoming rides
    /// </summary>
    Task<IEnumerable<Ride>> GetUpcomingRidesAsync();
    
    /// <summary>
    /// Get rides by status
    /// </summary>
    Task<IEnumerable<Ride>> GetByStatusAsync(RideStatus status);
    
    /// <summary>
    /// Update ride seats availability
    /// </summary>
    Task UpdateSeatsAvailableAsync(int rideId, int seatsChange);
}
