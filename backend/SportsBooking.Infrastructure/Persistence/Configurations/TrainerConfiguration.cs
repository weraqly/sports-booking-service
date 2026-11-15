using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.FullName).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Bio).HasMaxLength(2000);
        builder.Property(t => t.PhotoUrl).HasMaxLength(500);

        builder.HasOne(t => t.SportType)
            .WithMany()
            .HasForeignKey(t => t.SportTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
