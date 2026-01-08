using Microsoft.EntityFrameworkCore;
using RideShareApp.Core.Entities;
using RideShareApp.Core.Enums;
using RideShareApp.Core.Interfaces;
using RideShareApp.Infrastructure.Data;

namespace RideShareApp.Infrastructure.Repositories;

/// <summary>
/// Booking repository implementation
/// </summary>
public class BookingRepository : Repository<Booking>, IBookingRepository
{
    public BookingRepository(ApplicationDbContext context) : base(context)
    {
    }
    
    public async Task<Booking?> GetDetailedAsync(int bookingId)
    {
        return await _dbSet
            .Include(b => b.Ride)
                .ThenInclude(r => r.Driver)
            .Include(b => b.Passenger)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
    }
    
    public async Task<IEnumerable<Booking>> GetByPassengerIdAsync(string passengerId)
    {
        return await _dbSet
            .Include(b => b.Ride)
                .ThenInclude(r => r.Driver)
            .Where(b => b.PassengerId == passengerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Booking>> GetByRideIdAsync(int rideId)
    {
        return await _dbSet
            .Include(b => b.Passenger)
            .Where(b => b.RideId == rideId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Booking>> GetPendingBookingsForDriverAsync(string driverId)
    {
        return await _dbSet
            .Include(b => b.Ride)
            .Include(b => b.Passenger)
            .Where(b => b.Ride.DriverId == driverId)
            .Where(b => b.Status == BookingStatus.Pending)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Booking>> GetByStatusAsync(BookingStatus status)
    {
        return await _dbSet
            .Include(b => b.Ride)
            .Include(b => b.Passenger)
            .Where(b => b.Status == status)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<bool> HasExistingBookingAsync(int rideId, string passengerId)
    {
        return await _dbSet.AnyAsync(b => 
            b.RideId == rideId && 
            b.PassengerId == passengerId);
    }
    
    public async Task<IEnumerable<Booking>> GetAcceptedBookingsForRideAsync(int rideId)
    {
        return await _dbSet
            .Include(b => b.Passenger)
            .Where(b => b.RideId == rideId)
            .Where(b => b.Status == BookingStatus.Accepted)
            .ToListAsync();
    }
}
