namespace RideShareApp.Core.Interfaces;

/// <summary>
/// Unit of Work pattern interface for managing transactions
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// User repository
    /// </summary>
    IUserRepository Users { get; }
    
    /// <summary>
    /// Ride repository
    /// </summary>
    IRideRepository Rides { get; }
    
    /// <summary>
    /// Booking repository
    /// </summary>
    IBookingRepository Bookings { get; }
    
    /// <summary>
    /// Review repository
    /// </summary>
    IReviewRepository Reviews { get; }
    
    /// <summary>
    /// Notification repository
    /// </summary>
    INotificationRepository Notifications { get; }
    
    /// <summary>
    /// Car repository
    /// </summary>
    ICarRepository Cars { get; }
    
    /// <summary>
    /// Save all changes to the database
    /// </summary>
    Task<int> SaveChangesAsync();
    
    /// <summary>
    /// Begin a database transaction
    /// </summary>
    Task BeginTransactionAsync();
    
    /// <summary>
    /// Commit the current transaction
    /// </summary>
    Task CommitTransactionAsync();
    
    /// <summary>
    /// Rollback the current transaction
    /// </summary>
    Task RollbackTransactionAsync();
}
