using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideShareApp.Core.Entities;

namespace RideShareApp.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for Car
/// </summary>
public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Make)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(c => c.Model)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(c => c.Color)
            .HasMaxLength(50);
        
        builder.Property(c => c.LicensePlate)
            .HasMaxLength(20);
        
        builder.Property(c => c.CarImage)
            .HasMaxLength(500);
        
        builder.Property(c => c.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");
        
        // Unique index on UserId (one car per user)
        builder.HasIndex(c => c.UserId)
            .IsUnique()
            .HasDatabaseName("IX_Cars_UserId");
    }
}
