using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SportsBooking.Application.Abstractions.Events;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;
using SportsBooking.Infrastructure.Events;
using SportsBooking.Infrastructure.Persistence;
using SportsBooking.Infrastructure.Persistence.Repositories;
using SportsBooking.Infrastructure.Persistence.Seeding;
using SportsBooking.Infrastructure.Time;

namespace SportsBooking.Tests.Persistence;

public class PersistenceTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);
    private readonly SqliteTestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Seeder_FillsCatalog_AndRunsOnlyOnce()
    {
        await using (var context = _database.CreateContext())
        {
            await DataSeeder.SeedAsync(context, Now, TimeZoneResolver.Resolve(null));
            await DataSeeder.SeedAsync(context, Now, TimeZoneResolver.Resolve(null));
        }

        await using var check = _database.CreateContext();
        Assert.Equal(6, await check.SportTypes.CountAsync());
        Assert.Equal(2, await check.SportCenters.CountAsync());
        Assert.Equal(9, await check.Sections.CountAsync());
        Assert.True(await check.TimeSlots.CountAsync() > 100);
        Assert.All(await check.TimeSlots.ToListAsync(), slot => Assert.True(slot.StartsAt > Now));
    }

    [Fact]
    public async Task DatesAndPrices_RoundTripThroughSqlite()
    {
        var center = new SportCenter("Center", "Lviv", "Street 1");
        var sport = new SportType("Sport");
        var hall = new Hall(center.Id, sport.Id, "Hall", HallType.Court, 10, 123.45m);
        var slot = TimeSlot.ForHall(hall, Now, Now.AddHours(2));

        await using (var context = _database.CreateContext())
        {
            context.AddRange(center, sport, hall, slot);
            await context.SaveChangesAsync();
        }

        await using var check = _database.CreateContext();
        var loaded = await check.TimeSlots.SingleAsync(t => t.Id == slot.Id);
        Assert.Equal(246.9m, loaded.Price);
        Assert.Equal(DateTimeKind.Utc, loaded.StartsAt.Kind);
        Assert.Equal(Now, loaded.StartsAt);
    }

    [Fact]
    public async Task LoyaltyCard_TransactionsArePersisted()
    {
        var user = new User("card@test.com", "hash", "Card Owner");
        var card = new LoyaltyCard(user.Id, "SB-TEST-1", LoyaltyCardType.Premium, Now);
        card.Accrue(40, "Booking", Now);

        await using (var context = _database.CreateContext())
        {
            context.AddRange(user, card);
            await context.SaveChangesAsync();
        }

        await using var check = _database.CreateContext();
        var repository = new UserRepository(check);
        var loaded = await repository.GetWithLoyaltyCardAsync(user.Id);
        var transactions = await check.BonusTransactions.Where(t => t.LoyaltyCardId == card.Id).ToListAsync();

        Assert.Equal(40, loaded!.LoyaltyCard!.BonusBalance);
        Assert.Single(transactions);
        Assert.True(await repository.EmailExistsAsync(" CARD@test.com "));
    }

    [Fact]
    public async Task UnitOfWork_DispatchesDomainEventsAfterSave()
    {
        var recorder = new RecordingHandler();
        var services = new ServiceCollection()
            .AddSingleton<IDomainEventHandler<BookingCreatedEvent>>(recorder)
            .BuildServiceProvider();

        await using var context = _database.CreateContext();
        var user = new User("events@test.com", "hash", "Events");
        var center = new SportCenter("Center", "Lviv", "Street 1");
        var sport = new SportType("Events sport");
        var hall = new Hall(center.Id, sport.Id, "Hall", HallType.Court, 10, 100m);
        var slot = TimeSlot.ForHall(hall, Now, Now.AddHours(1));
        var booking = new Booking(user.Id, slot.Id, BookingType.Hall, 100m, 0m, null, null, null, Now);
        context.AddRange(user, center, sport, hall, slot, booking);

        IUnitOfWork unitOfWork = new UnitOfWork(context, new DomainEventDispatcher(services));
        await unitOfWork.SaveChangesAsync();

        Assert.Equal(booking.Id, Assert.Single(recorder.Received).BookingId);
        Assert.Empty(booking.DomainEvents);
    }

    [Fact]
    public async Task TimeSlot_ConcurrentReservation_IsRejected()
    {
        var center = new SportCenter("Center", "Lviv", "Street 1");
        var sport = new SportType("Concurrency sport");
        var hall = new Hall(center.Id, sport.Id, "Hall", HallType.Court, 10, 100m);
        var slot = TimeSlot.ForHall(hall, Now, Now.AddHours(1));

        await using (var context = _database.CreateContext())
        {
            context.AddRange(center, sport, hall, slot);
            await context.SaveChangesAsync();
        }

        var services = new ServiceCollection().BuildServiceProvider();
        await using var first = _database.CreateContext();
        await using var second = _database.CreateContext();
        var firstSlot = await first.TimeSlots.SingleAsync(t => t.Id == slot.Id);
        var secondSlot = await second.TimeSlots.SingleAsync(t => t.Id == slot.Id);

        firstSlot.Reserve();
        secondSlot.Reserve();
        await new UnitOfWork(first, new DomainEventDispatcher(services)).SaveChangesAsync();

        await Assert.ThrowsAsync<ConcurrencyConflictException>(() =>
            new UnitOfWork(second, new DomainEventDispatcher(services)).SaveChangesAsync());
    }

    private sealed class RecordingHandler : IDomainEventHandler<BookingCreatedEvent>
    {
        public List<BookingCreatedEvent> Received { get; } = [];

        public Task HandleAsync(BookingCreatedEvent domainEvent, CancellationToken cancellationToken)
        {
            Received.Add(domainEvent);
            return Task.CompletedTask;
        }
    }
}
