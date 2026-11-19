using Microsoft.EntityFrameworkCore;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Infrastructure.Persistence.Seeding;

public sealed class SeedUser
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
}

public static class UserSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        IEnumerable<SeedUser> seedUsers,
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

            context.Users.Add(new User(email, passwordHasher.Hash(seed.Password), seed.FullName, seed.Role));
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
