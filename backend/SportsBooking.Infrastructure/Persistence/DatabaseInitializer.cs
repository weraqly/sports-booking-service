using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Infrastructure.Persistence.Seeding;

namespace SportsBooking.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var clock = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();

        await context.Database.MigrateAsync(cancellationToken);

        if (configuration.GetValue("Database:SeedDemoData", true))
        {
            await DataSeeder.SeedAsync(context, clock.UtcNow, clock.LocalTimeZone, cancellationToken);
        }

        var seedUsers = configuration.GetSection("Seed:Users").Get<List<SeedUser>>() ?? [];
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        await UserSeeder.SeedAsync(context, passwordHasher, seedUsers, clock.UtcNow, cancellationToken);
    }
}
