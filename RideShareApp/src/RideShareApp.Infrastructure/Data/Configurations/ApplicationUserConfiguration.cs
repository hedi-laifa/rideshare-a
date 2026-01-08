using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideShareApp.Core.Entities;

namespace RideShareApp.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for ApplicationUser
/// </summary>
public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(u => u.Avatar)
            .HasMaxLength(500);
        
        builder.Property(u => u.Bio)
            .HasMaxLength(500);
        
        builder.Property(u => u.Location)
            .HasMaxLength(255);
        
        builder.Property(u => u.TotalDistance)
            .HasPrecision(18, 2)
            .HasDefaultValue(0);
        
        builder.Property(u => u.RidesGiven)
            .HasDefaultValue(0);
        
        builder.Property(u => u.RidesTaken)
            .HasDefaultValue(0);
        
        builder.Property(u => u.IsVerified)
            .HasDefaultValue(false);
        
        builder.Property(u => u.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");
        
        // Relationships
        builder.HasMany(u => u.RidesAsDriver)
            .WithOne(r => r.Driver)
            .HasForeignKey(r => r.DriverId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(u => u.BookingsAsPassenger)
            .WithOne(b => b.Passenger)
            .HasForeignKey(b => b.PassengerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(u => u.GivenReviews)
            .WithOne(r => r.Reviewer)
            .HasForeignKey(r => r.ReviewerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(u => u.ReceivedReviews)
            .WithOne(r => r.Reviewee)
            .HasForeignKey(r => r.RevieweeId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(u => u.NotificationsReceived)
            .WithOne(n => n.Recipient)
            .HasForeignKey(n => n.RecipientId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(u => u.NotificationsSent)
            .WithOne(n => n.Sender!)
            .HasForeignKey(n => n.SenderId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(u => u.Car)
            .WithOne(c => c.User)
            .HasForeignKey<Car>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
