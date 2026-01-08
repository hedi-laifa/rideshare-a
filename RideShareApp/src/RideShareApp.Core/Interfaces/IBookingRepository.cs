using RideShareApp.Core.Entities;
using RideShareApp.Core.Enums;

namespace RideShareApp.Core.Interfaces;

/// <summary>
/// Repository interface for Booking operations
/// </summary>
public interface IBookingRepository : IRepository<Booking>
{
    /// <summary>
    /// Get booking with ride and passenger information
    /// </summary>
    Task<Booking?> GetDetailedAsync(int bookingId);
    
    /// <summary>
    /// Get bookings by passenger ID
    /// </summary>
    Task<IEnumerable<Booking>> GetByPassengerIdAsync(string passengerId);
    
    /// <summary>
    /// Get bookings by ride ID
    /// </summary>
    Task<IEnumerable<Booking>> GetByRideIdAsync(int rideId);
    
    /// <summary>
    /// Get pending bookings for a driver
    /// </summary>
    Task<IEnumerable<Booking>> GetPendingBookingsForDriverAsync(string driverId);
    
    /// <summary>
    /// Get bookings by status
    /// </summary>
    Task<IEnumerable<Booking>> GetByStatusAsync(BookingStatus status);
    
    /// <summary>
    /// Check if user already has a booking for a ride
    /// </summary>
    Task<bool> HasExistingBookingAsync(int rideId, string passengerId);
    
    /// <summary>
    /// Get accepted bookings for a ride
    /// </summary>
    Task<IEnumerable<Booking>> GetAcceptedBookingsForRideAsync(int rideId);
}
