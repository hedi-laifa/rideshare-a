using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideShareApp.Core.Entities;

namespace RideShareApp.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for Review
/// </summary>
public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.Rating)
            .IsRequired();
        
        builder.Property(r => r.Comment)
            .HasMaxLength(1000);
        
        builder.Property(r => r.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");
        
        // Unique constraint: one review per reviewer per reviewee per ride
        builder.HasIndex(r => new { r.RideId, r.ReviewerId, r.RevieweeId })
            .IsUnique()
            .HasDatabaseName("IX_Reviews_RideId_ReviewerId_RevieweeId");
        
        // Index for querying user ratings
        builder.HasIndex(r => new { r.RevieweeId, r.Rating })
            .HasDatabaseName("IX_Reviews_RevieweeId_Rating");
        
        // Check constraint for rating
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Reviews_Rating", 
            "[Rating] >= 1 AND [Rating] <= 5"));
        
        // Check constraint: reviewer cannot be reviewee
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Reviews_DifferentUsers", 
            "[ReviewerId] != [RevieweeId]"));
    }
}
