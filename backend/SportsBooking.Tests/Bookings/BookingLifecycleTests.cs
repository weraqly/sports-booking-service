using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SportsBooking.Application.Bookings;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Infrastructure.Events;
using SportsBooking.Infrastructure.Persistence;
using SportsBooking.Infrastructure.Persistence.Repositories;
using SportsBooking.Tests.Persistence;
using SportsBooking.Tests.Support;

namespace SportsBooking.Tests.Bookings;

public class BookingLifecycleTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);
    private readonly SqliteTestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Process_ExpiresStalePendingAndCompletesFinished()
    {
        var user = new User("life@test.com", "hash", "Life");
        var center = new SportCenter("Center", "Lviv", "Street 1");
        var sport = new SportType("Lifecycle");
        var hall = new Hall(center.Id, sport.Id, "Hall", HallType.Court, 10, 100m);
        var futureSlot = TimeSlot.ForHall(hall, Now.AddDays(1), Now.AddDays(1).AddHours(1));
        var pastSlot = TimeSlot.ForHall(hall, Now.AddHours(-3), Now.AddHours(-2));
        var freshSlot = TimeSlot.ForHall(hall, Now.AddDays(2), Now.AddDays(2).AddHours(1));
        futureSlot.Reserve();
        pastSlot.Reserve();
        freshSlot.Reserve();

        var stale = new Booking(user.Id, futureSlot.Id, BookingType.Hall, 100m, 0m, null, null, null, Now.AddHours(-1));
        var finished = new Booking(user.Id, pastSlot.Id, BookingType.Hall, 100m, 0m, null, null, null, Now.AddDays(-1));
        finished.Confirm(Now.AddDays(-1));
        var fresh = new Booking(user.Id, freshSlot.Id, BookingType.Hall, 100m, 0m, null, null, null, Now.AddMinutes(-5));

        await using (var setup = _database.CreateContext())
        {
            setup.AddRange(user, center, sport, hall, futureSlot, pastSlot, freshSlot, stale, finished, fresh);
            await setup.SaveChangesAsync();
        }

        await using var context = _database.CreateContext();
        var service = new BookingLifecycleService(
            new BookingRepository(context),
            new UnitOfWork(context, new DomainEventDispatcher(new ServiceCollection().BuildServiceProvider())),
            new FakeClock(Now),
            Options.Create(new BookingOptions { PendingExpirationMinutes = 30 }));

        var result = await service.ProcessAsync();

        Assert.Equal(new BookingLifecycleResult(1, 1), result);
        await using var check = _database.CreateContext();
        var statuses = await check.Bookings.ToDictionaryAsync(b => b.Id, b => b.Status);
        Assert.Equal(BookingStatus.Cancelled, statuses[stale.Id]);
        Assert.Equal(BookingStatus.Completed, statuses[finished.Id]);
        Assert.Equal(BookingStatus.Pending, statuses[fresh.Id]);
        Assert.Equal(0, (await check.TimeSlots.SingleAsync(t => t.Id == futureSlot.Id)).BookedCount);
    }
}
