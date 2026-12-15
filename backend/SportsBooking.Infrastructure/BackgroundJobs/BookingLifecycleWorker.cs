using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SportsBooking.Application.Bookings;

namespace SportsBooking.Infrastructure.BackgroundJobs;

public class BookingLifecycleWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<BookingOptions> options,
    ILogger<BookingLifecycleWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(options.Value.LifecycleIntervalMinutes));

        do
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var service = scope.ServiceProvider.GetRequiredService<IBookingLifecycleService>();
                var result = await service.ProcessAsync(stoppingToken);

                if (result.Expired + result.Completed > 0)
                {
                    logger.LogInformation("Bookings expired: {Expired}, completed: {Completed}", result.Expired, result.Completed);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Booking lifecycle processing failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
