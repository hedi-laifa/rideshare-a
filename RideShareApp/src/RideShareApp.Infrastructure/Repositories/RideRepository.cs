using Microsoft.EntityFrameworkCore;
using RideShareApp.Core.Entities;
using RideShareApp.Core.Enums;
using RideShareApp.Core.Interfaces;
using RideShareApp.Infrastructure.Data;

namespace RideShareApp.Infrastructure.Repositories;

/// <summary>
/// Ride repository implementation
/// </summary>
public class RideRepository : Repository<Ride>, IRideRepository
{
    public RideRepository(ApplicationDbContext context) : base(context)
    {
    }
    
    public async Task<Ride?> GetWithDriverAsync(int rideId)
    {
        return await _dbSet
            .Include(r => r.Driver)
            .FirstOrDefaultAsync(r => r.Id == rideId);
    }
    
    public async Task<Ride?> GetDetailedAsync(int rideId)
    {
        return await _dbSet
            .Include(r => r.Driver)
            .Include(r => r.Bookings)
                .ThenInclude(b => b.Passenger)
            .Include(r => r.Reviews)
                .ThenInclude(rv => rv.Reviewer)
            .FirstOrDefaultAsync(r => r.Id == rideId);
    }
    
    public async Task<(IEnumerable<Ride> Rides, int TotalCount)> SearchRidesAsync(
        string? origin,
        string? destination,
        DateTime? departureDate,
        int? minSeats,
        decimal? maxPrice,
        bool? instantBooking,
        int page,
        int pageSize)
    {
        var query = _dbSet
            .Include(r => r.Driver)
            .Where(r => r.Status == RideStatus.Upcoming)
            .Where(r => r.SeatsAvailable > 0)
            .Where(r => r.DepartureTime > DateTime.UtcNow)
            .AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(origin))
        {
            query = query.Where(r => r.Origin.Contains(origin));
        }
        
        if (!string.IsNullOrWhiteSpace(destination))
        {
            query = query.Where(r => r.Destination.Contains(destination));
        }
        
        if (departureDate.HasValue)
        {
            var startDate = departureDate.Value.Date;
            var endDate = startDate.AddDays(1);
            query = query.Where(r => r.DepartureTime >= startDate && r.DepartureTime < endDate);
        }
        
        if (minSeats.HasValue)
        {
            query = query.Where(r => r.SeatsAvailable >= minSeats.Value);
        }
        
        if (maxPrice.HasValue)
        {
            query = query.Where(r => r.Price <= maxPrice.Value);
        }
        
        if (instantBooking.HasValue)
        {
            query = query.Where(r => r.InstantBooking == instantBooking.Value);
        }
        
        var totalCount = await query.CountAsync();
        
        var rides = await query
            .OrderBy(r => r.DepartureTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        return (rides, totalCount);
    }
    
    public async Task<IEnumerable<Ride>> GetByDriverIdAsync(string driverId)
    {
        return await _dbSet
            .Include(r => r.Bookings)
            .Where(r => r.DriverId == driverId)
            .OrderByDescending(r => r.DepartureTime)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Ride>> GetUpcomingRidesAsync()
    {
        return await _dbSet
            .Include(r => r.Driver)
            .Where(r => r.Status == RideStatus.Upcoming)
            .Where(r => r.DepartureTime > DateTime.UtcNow)
            .OrderBy(r => r.DepartureTime)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Ride>> GetByStatusAsync(RideStatus status)
    {
        return await _dbSet
            .Include(r => r.Driver)
            .Where(r => r.Status == status)
            .OrderByDescending(r => r.DepartureTime)
            .ToListAsync();
    }
    
    public async Task UpdateSeatsAvailableAsync(int rideId, int seatsChange)
    {
        var ride = await GetByIdAsync(rideId);
        if (ride != null)
        {
            ride.SeatsAvailable += seatsChange;
            Update(ride);
        }
    }
}
