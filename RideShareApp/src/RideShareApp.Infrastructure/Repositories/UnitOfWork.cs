using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RideShareApp.Core.Interfaces;
using RideShareApp.Infrastructure.Data;

namespace RideShareApp.Infrastructure.Repositories;

/// <summary>
/// Unit of Work implementation
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;
    
    public IUserRepository Users { get; }
    public IRideRepository Rides { get; }
    public IBookingRepository Bookings { get; }
    public IReviewRepository Reviews { get; }
    public INotificationRepository Notifications { get; }
    public ICarRepository Cars { get; }
    
    public UnitOfWork(
        ApplicationDbContext context,
        IUserRepository userRepository,
        IRideRepository rideRepository,
        IBookingRepository bookingRepository,
        IReviewRepository reviewRepository,
        INotificationRepository notificationRepository,
        ICarRepository carRepository)
    {
        _context = context;
        Users = userRepository;
        Rides = rideRepository;
        Bookings = bookingRepository;
        Reviews = reviewRepository;
        Notifications = notificationRepository;
        Cars = carRepository;
    }
    
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
    
    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }
    
    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
    
    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
    
    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
