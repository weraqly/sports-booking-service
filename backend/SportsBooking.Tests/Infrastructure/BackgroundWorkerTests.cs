using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Notifications;
using SportsBooking.Infrastructure.BackgroundJobs;

namespace SportsBooking.Tests.Infrastructure;

public class BackgroundWorkerTests
{
    private sealed class CallCounter(bool failFirst)
    {
        private int _calls;
        private readonly TaskCompletionSource _called = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public int Calls => _calls;
        public Task Called => _called.Task;

        public void Hit()
        {
            var number = Interlocked.Increment(ref _calls);
            _called.TrySetResult();

            if (failFirst && number == 1)
            {
                throw new InvalidOperationException("Database is unavailable");
            }
        }
    }

    private sealed class FakeReminders(CallCounter counter) : ITrainingReminderService
    {
        public Task<NotificationsSentDto> SendDueRemindersAsync(CancellationToken cancellationToken = default)
        {
            counter.Hit();
            return Task.FromResult(new NotificationsSentDto(2));
        }
    }

    private sealed class FakeLifecycle(CallCounter counter) : IBookingLifecycleService
    {
        public Task<BookingLifecycleResult> ProcessAsync(CancellationToken cancellationToken = default)
        {
            counter.Hit();
            return Task.FromResult(new BookingLifecycleResult(1, 1));
        }
    }

    private static async Task RunUntilCalledAsync(BackgroundService worker, CallCounter counter)
    {
        await worker.StartAsync(CancellationToken.None);
        var finished = await Task.WhenAny(counter.Called, Task.Delay(TimeSpan.FromSeconds(5)));
        await worker.StopAsync(CancellationToken.None);

        Assert.Same(counter.Called, finished);
        Assert.Equal(1, counter.Calls);
        Assert.True(worker.ExecuteTask!.IsCompleted);
        Assert.False(worker.ExecuteTask.IsFaulted);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ReminderWorker_RunsOnStart_AndSurvivesFailures(bool failFirst)
    {
        var counter = new CallCounter(failFirst);
        var provider = new ServiceCollection()
            .AddScoped<ITrainingReminderService>(_ => new FakeReminders(counter))
            .BuildServiceProvider();
        var worker = new TrainingReminderWorker(
            provider.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new NotificationOptions { ReminderIntervalMinutes = 60 }),
            NullLogger<TrainingReminderWorker>.Instance);

        await RunUntilCalledAsync(worker, counter);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LifecycleWorker_RunsOnStart_AndSurvivesFailures(bool failFirst)
    {
        var counter = new CallCounter(failFirst);
        var provider = new ServiceCollection()
            .AddScoped<IBookingLifecycleService>(_ => new FakeLifecycle(counter))
            .BuildServiceProvider();
        var worker = new BookingLifecycleWorker(
            provider.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new BookingOptions { LifecycleIntervalMinutes = 60 }),
            NullLogger<BookingLifecycleWorker>.Instance);

        await RunUntilCalledAsync(worker, counter);
    }
}
