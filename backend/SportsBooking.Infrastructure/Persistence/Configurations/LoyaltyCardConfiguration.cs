using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class LoyaltyCardConfiguration : IEntityTypeConfiguration<LoyaltyCard>
{
    public void Configure(EntityTypeBuilder<LoyaltyCard> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Number).HasMaxLength(30).IsRequired();
        builder.HasIndex(c => c.Number).IsUnique();
        builder.HasIndex(c => c.UserId).IsUnique();

        builder.HasMany(c => c.Transactions)
            .WithOne()
            .HasForeignKey(t => t.LoyaltyCardId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Transactions)
            .HasField("_transactions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
