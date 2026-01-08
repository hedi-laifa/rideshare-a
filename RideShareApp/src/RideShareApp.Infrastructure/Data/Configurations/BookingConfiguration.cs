using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideShareApp.Core.Entities;
using RideShareApp.Core.Enums;

namespace RideShareApp.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for Booking
/// </summary>
public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);
        
        builder.Property(b => b.Seats)
            .IsRequired()
            .HasDefaultValue(1);
        
        builder.Property(b => b.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(BookingStatus.Pending);
        
        builder.Property(b => b.Message)
            .HasMaxLength(1000);
        
        builder.Property(b => b.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");
        
        // Unique constraint: one booking per user per ride
        builder.HasIndex(b => new { b.RideId, b.PassengerId })
            .IsUnique()
            .HasDatabaseName("IX_Bookings_RideId_PassengerId");
        
        // Indexes
        builder.HasIndex(b => b.Status)
            .HasDatabaseName("IX_Bookings_Status");
        
        builder.HasIndex(b => new { b.RideId, b.Status })
            .HasDatabaseName("IX_Bookings_RideId_Status");
        
        builder.HasIndex(b => b.PassengerId)
            .HasDatabaseName("IX_Bookings_PassengerId");
    }
}
