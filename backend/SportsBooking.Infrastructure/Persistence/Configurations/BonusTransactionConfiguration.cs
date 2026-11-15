using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class BonusTransactionConfiguration : IEntityTypeConfiguration<BonusTransaction>
{
    public void Configure(EntityTypeBuilder<BonusTransaction> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Description).HasMaxLength(300).IsRequired();
        builder.HasIndex(t => new { t.LoyaltyCardId, t.CreatedAt });
    }
}
