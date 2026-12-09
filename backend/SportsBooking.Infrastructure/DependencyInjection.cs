using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Loyalty;
using SportsBooking.Application.Memberships;
using SportsBooking.Application.Notifications;
using SportsBooking.Infrastructure.Notifications;
using SportsBooking.Application.Payments;
using SportsBooking.Application.Abstractions.Files;
using SportsBooking.Infrastructure.BackgroundJobs;
using SportsBooking.Infrastructure.Files;
using SportsBooking.Infrastructure.Payments;
using SportsBooking.Infrastructure.Payments.FakePay;
using SportsBooking.Infrastructure.Events;
using SportsBooking.Infrastructure.Persistence;
using SportsBooking.Infrastructure.Persistence.Repositories;
using SportsBooking.Infrastructure.Queries;
using SportsBooking.Infrastructure.Security;
using SportsBooking.Infrastructure.Time;

namespace SportsBooking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        var connectionString = BuildConnectionString(
            configuration.GetConnectionString("Default") ?? "Data Source=sportsbooking.db",
            contentRootPath);

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITimeSlotRepository, TimeSlotRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<ILoyaltyCardRepository, LoyaltyCardRepository>();
        services.AddScoped<IMembershipRepository, MembershipRepository>();
        services.AddSingleton<FakePayClient>();
        services.AddSingleton<IPaymentGateway, FakePayGatewayAdapter>();
        services.AddScoped<INotificationDeliveryChannel, EmailLogNotificationChannel>();

        var uploadsPath = configuration.GetValue("Storage:UploadsPath", "uploads")!;
        var fileStorage = new LocalFileStorage(Path.IsPathRooted(uploadsPath) ? uploadsPath : Path.Combine(contentRootPath, uploadsPath));
        Directory.CreateDirectory(fileStorage.RootPath);
        services.AddSingleton(fileStorage);
        services.AddSingleton<IFileStorage>(fileStorage);
        services.AddScoped<IBookingQueries, BookingQueries>();
        services.AddScoped<ICatalogQueries, CatalogQueries>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddSingleton<IDateTimeProvider>(new SystemDateTimeProvider(TimeZoneResolver.Resolve(configuration["App:TimeZone"])));

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddOptions<BookingOptions>()
            .Bind(configuration.GetSection(BookingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<NotificationOptions>()
            .Bind(configuration.GetSection(NotificationOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        if (configuration.GetValue("Notifications:ReminderWorkerEnabled", true))
        {
            services.AddHostedService<TrainingReminderWorker>();
        }

        services.AddOptions<LoyaltyOptions>()
            .Bind(configuration.GetSection(LoyaltyOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<MembershipOptions>()
            .Bind(configuration.GetSection(MembershipOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        if (configuration.GetValue("Booking:LifecycleWorkerEnabled", true))
        {
            services.AddHostedService<BookingLifecycleWorker>();
        }

        return services;
    }

    private static string BuildConnectionString(string connectionString, string contentRootPath)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString);

        if (builder.DataSource != ":memory:" && !Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.Combine(contentRootPath, builder.DataSource);
        }

        return builder.ToString();
    }
}
