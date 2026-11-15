using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Title).HasMaxLength(150).IsRequired();
        builder.Property(m => m.CompanyName).HasMaxLength(200);
        builder.HasIndex(m => new { m.UserId, m.ExpiresAt });
    }
}
