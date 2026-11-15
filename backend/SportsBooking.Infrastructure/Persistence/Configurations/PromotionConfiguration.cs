using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Title).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000).IsRequired();
        builder.HasIndex(p => new { p.IsActive, p.StartsAt, p.EndsAt });

        builder.HasOne(p => p.SportType)
            .WithMany()
            .HasForeignKey(p => p.SportTypeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
