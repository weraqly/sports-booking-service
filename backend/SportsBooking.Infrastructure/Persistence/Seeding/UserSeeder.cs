using Microsoft.EntityFrameworkCore;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Loyalty;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Infrastructure.Persistence.Seeding;

public sealed class SeedUser
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public LoyaltyCardType CardType { get; set; } = LoyaltyCardType.Standard;
    public int BonusPoints { get; set; }
}

public static class UserSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        IEnumerable<SeedUser> seedUsers,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        foreach (var seed in seedUsers)
        {
            if (string.IsNullOrWhiteSpace(seed.Email) || string.IsNullOrWhiteSpace(seed.Password))
            {
                continue;
            }

            var email = seed.Email.Trim().ToLowerInvariant();

            if (await context.Users.AnyAsync(u => u.Email == email, cancellationToken))
            {
                continue;
            }

            var user = new User(email, passwordHasher.Hash(seed.Password), seed.FullName, seed.Role);
            context.Users.Add(user);

            if (seed.Role == UserRole.User)
            {
                var card = new LoyaltyCard(user.Id, LoyaltyCardNumber.Generate(), seed.CardType, utcNow);

                if (seed.BonusPoints > 0)
                {
                    card.Adjust(seed.BonusPoints, LoyaltyCardIssuer.WelcomeDescription, utcNow);
                }

                context.LoyaltyCards.Add(card);
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
