using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class SportCenterConfiguration : IEntityTypeConfiguration<SportCenter>
{
    public void Configure(EntityTypeBuilder<SportCenter> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(150).IsRequired();
        builder.Property(c => c.City).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Address).HasMaxLength(250).IsRequired();
        builder.Property(c => c.Phone).HasMaxLength(30);
        builder.Property(c => c.Description).HasMaxLength(2000);

        builder.HasMany(c => c.Halls)
            .WithOne(h => h.SportCenter)
            .HasForeignKey(h => h.SportCenterId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
