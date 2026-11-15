using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class SectionConfiguration : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).HasMaxLength(150).IsRequired();
        builder.Property(s => s.Description).HasMaxLength(2000);
        builder.HasIndex(s => new { s.SportTypeId, s.Level, s.AgeCategory });

        builder.HasOne(s => s.SportType)
            .WithMany()
            .HasForeignKey(s => s.SportTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Hall)
            .WithMany(h => h.Sections)
            .HasForeignKey(s => s.HallId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Trainer)
            .WithMany(t => t.Sections)
            .HasForeignKey(s => s.TrainerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(s => s.TimeSlots)
            .WithOne(t => t.Section)
            .HasForeignKey(t => t.SectionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
