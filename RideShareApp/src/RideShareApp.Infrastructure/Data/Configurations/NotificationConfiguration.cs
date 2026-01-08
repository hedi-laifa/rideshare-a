using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideShareApp.Core.Entities;

namespace RideShareApp.Infrastructure.Data.Configurations;

/// <summary>
/// Entity configuration for Notification
/// </summary>
public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(n => n.Id);
        
        builder.Property(n => n.NotificationType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);
        
        builder.Property(n => n.Title)
            .IsRequired()
            .HasMaxLength(255);
        
        builder.Property(n => n.Message)
            .IsRequired()
            .HasMaxLength(1000);
        
        builder.Property(n => n.IsRead)
            .HasDefaultValue(false);
        
        builder.Property(n => n.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");
        
        // Indexes
        builder.HasIndex(n => new { n.RecipientId, n.IsRead })
            .HasDatabaseName("IX_Notifications_RecipientId_IsRead");
        
        builder.HasIndex(n => n.NotificationType)
            .HasDatabaseName("IX_Notifications_Type");
        
        builder.HasIndex(n => n.CreatedAt)
            .IsDescending()
            .HasDatabaseName("IX_Notifications_CreatedAt");
        
        // Relationships with optional foreign keys
        builder.HasOne(n => n.Ride)
            .WithMany()
            .HasForeignKey(n => n.RideId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
        
        builder.HasOne(n => n.Booking)
            .WithMany()
            .HasForeignKey(n => n.BookingId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
    }
}
