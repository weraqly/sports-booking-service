using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class TimeSlotConfiguration : IEntityTypeConfiguration<TimeSlot>
{
    public void Configure(EntityTypeBuilder<TimeSlot> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.BookedCount).IsConcurrencyToken();
        builder.HasIndex(t => new { t.HallId, t.StartsAt });
        builder.HasIndex(t => t.SectionId);
    }
}
