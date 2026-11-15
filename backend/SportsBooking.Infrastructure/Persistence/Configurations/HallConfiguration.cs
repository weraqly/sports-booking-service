using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class HallConfiguration : IEntityTypeConfiguration<Hall>
{
    public void Configure(EntityTypeBuilder<Hall> builder)
    {
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Name).HasMaxLength(150).IsRequired();
        builder.Property(h => h.Description).HasMaxLength(2000);
        builder.Property(h => h.PhotoUrl).HasMaxLength(500);

        builder.HasOne(h => h.SportType)
            .WithMany()
            .HasForeignKey(h => h.SportTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(h => h.TimeSlots)
            .WithOne(t => t.Hall)
            .HasForeignKey(t => t.HallId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
