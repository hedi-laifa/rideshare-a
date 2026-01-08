using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideShareApp.Core.Entities;
using RideShareApp.Core.Enums;

namespace RideShareApp.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for Ride
/// </summary>
public class RideConfiguration : IEntityTypeConfiguration<Ride>
{
    public void Configure(EntityTypeBuilder<Ride> builder)
    {
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.Origin)
            .IsRequired()
            .HasMaxLength(255);
        
        builder.Property(r => r.OriginAddress)
            .HasMaxLength(500);
        
        builder.Property(r => r.Destination)
            .IsRequired()
            .HasMaxLength(255);
        
        builder.Property(r => r.DestinationAddress)
            .HasMaxLength(500);
        
        builder.Property(r => r.DepartureTime)
            .IsRequired();
        
        builder.Property(r => r.Price)
            .IsRequired()
            .HasPrecision(10, 2);
        
        builder.Property(r => r.SeatsAvailable)
            .IsRequired();
        
        builder.Property(r => r.TotalSeats)
            .IsRequired();
        
        builder.Property(r => r.Description)
            .HasMaxLength(1000);
        
        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(RideStatus.Upcoming);
        
        builder.Property(r => r.InstantBooking)
            .HasDefaultValue(false);
        
        builder.Property(r => r.SmokingAllowed)
            .HasDefaultValue(false);
        
        builder.Property(r => r.PetsAllowed)
            .HasDefaultValue(false);
        
        builder.Property(r => r.LuggageAllowed)
            .HasDefaultValue(true);
        
        builder.Property(r => r.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");
        
        // Indexes for performance
        builder.HasIndex(r => new { r.Origin, r.Destination })
            .HasDatabaseName("IX_Rides_Origin_Destination");
        
        builder.HasIndex(r => r.DepartureTime)
            .HasDatabaseName("IX_Rides_DepartureTime");
        
        builder.HasIndex(r => r.Status)
            .HasDatabaseName("IX_Rides_Status");
        
        builder.HasIndex(r => r.DriverId)
            .HasDatabaseName("IX_Rides_DriverId");
        
        // Relationships
        builder.HasMany(r => r.Bookings)
            .WithOne(b => b.Ride)
            .HasForeignKey(b => b.RideId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(r => r.Reviews)
            .WithOne(rv => rv.Ride)
            .HasForeignKey(rv => rv.RideId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Ignore computed properties
        builder.Ignore(r => r.SeatsBooked);
        builder.Ignore(r => r.IsFull);
    }
}
