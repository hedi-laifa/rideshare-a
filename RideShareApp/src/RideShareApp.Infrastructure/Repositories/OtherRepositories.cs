using Microsoft.EntityFrameworkCore;
using RideShareApp.Core.Entities;
using RideShareApp.Core.Interfaces;
using RideShareApp.Infrastructure.Data;

namespace RideShareApp.Infrastructure.Repositories;

public class UserRepository : Repository<ApplicationUser>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }
    
    public async Task<ApplicationUser?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }
    
    public async Task<ApplicationUser?> GetWithCarAsync(string userId)
    {
        return await _dbSet
            .Include(u => u.Car)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }
    
    public async Task<double> GetAverageRatingAsync(string userId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.RevieweeId == userId)
            .ToListAsync();
        
        return reviews.Any() ? reviews.Average(r => r.Rating) : 0.0;
    }
    
    public async Task<decimal> GetTotalEarningsAsync(string userId)
    {
        var earnings = await _context.Bookings
            .Include(b => b.Ride)
            .Where(b => b.Ride.DriverId == userId)
            .Where(b => b.Status == Core.Enums.BookingStatus.Accepted)
            .SumAsync(b => b.Seats * b.Ride.Price);
        
        return earnings;
    }
    
    public async Task<int> GetReviewsCountAsync(string userId)
    {
        return await _context.Reviews
            .Where(r => r.RevieweeId == userId)
            .CountAsync();
    }
}

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(ApplicationDbContext context) : base(context)
    {
    }
    
    public async Task<IEnumerable<Review>> GetUserReviewsAsync(string userId)
    {
        return await _dbSet
            .Include(r => r.Reviewer)
            .Include(r => r.Ride)
            .Where(r => r.RevieweeId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Review>> GetRideReviewsAsync(int rideId)
    {
        return await _dbSet
            .Include(r => r.Reviewer)
            .Include(r => r.Reviewee)
            .Where(r => r.RideId == rideId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<bool> ReviewExistsAsync(int rideId, string reviewerId, string revieweeId)
    {
        return await _dbSet.AnyAsync(r => 
            r.RideId == rideId && 
            r.ReviewerId == reviewerId && 
            r.RevieweeId == revieweeId);
    }
    
    public async Task<double> GetAverageRatingAsync(string userId)
    {
        var reviews = await _dbSet
            .Where(r => r.RevieweeId == userId)
            .ToListAsync();
        
        return reviews.Any() ? reviews.Average(r => r.Rating) : 0.0;
    }
}

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
    public NotificationRepository(ApplicationDbContext context) : base(context)
    {
    }
    
    public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId, int limit = 50)
    {
        return await _dbSet
            .Include(n => n.Sender)
            .Where(n => n.RecipientId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(limit)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(string userId)
    {
        return await _dbSet
            .Include(n => n.Sender)
            .Where(n => n.RecipientId == userId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }
    
    public async Task<int> GetUnreadCountAsync(string userId)
    {
        return await _dbSet.CountAsync(n => n.RecipientId == userId && !n.IsRead);
    }
    
    public async Task MarkAsReadAsync(int notificationId)
    {
        var notification = await _dbSet.FindAsync(notificationId);
        if (notification != null)
        {
            notification.MarkAsRead();
        }
    }
    
    public async Task MarkAllAsReadAsync(string userId)
    {
        var notifications = await _dbSet
            .Where(n => n.RecipientId == userId && !n.IsRead)
            .ToListAsync();
        
        foreach (var notification in notifications)
        {
            notification.MarkAsRead();
        }
    }
}

public class CarRepository : Repository<Car>, ICarRepository
{
    public CarRepository(ApplicationDbContext context) : base(context)
    {
    }
    
    public async Task<Car?> GetByUserIdAsync(string userId)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.UserId == userId);
    }
    
    public async Task<bool> UserHasCarAsync(string userId)
    {
        return await _dbSet.AnyAsync(c => c.UserId == userId);
    }
}
