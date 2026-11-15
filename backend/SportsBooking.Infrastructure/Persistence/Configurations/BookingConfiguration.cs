using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Notes).HasMaxLength(1000);
        builder.Property(b => b.CancellationReason).HasMaxLength(500);
        builder.HasIndex(b => new { b.UserId, b.Status });
        builder.HasIndex(b => b.TimeSlotId);

        builder.HasOne(b => b.TimeSlot)
            .WithMany()
            .HasForeignKey(b => b.TimeSlotId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Membership)
            .WithMany()
            .HasForeignKey(b => b.MembershipId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<Promotion>()
            .WithMany()
            .HasForeignKey(b => b.PromotionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
