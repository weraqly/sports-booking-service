using SportsBooking.Application.Bookings;
using SportsBooking.Application.Bookings.Pricing;
using SportsBooking.Application.Bookings.Validation;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Common;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Tests.Support;

namespace SportsBooking.Tests.Bookings;

public class BookingValidationTests
{
    private static readonly DateTime Now = new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);

    private static (Hall Hall, Section Section) CreateSection(AgeCategory ageCategory = AgeCategory.Adults, int places = 10)
    {
        var hall = new Hall(Guid.NewGuid(), Guid.NewGuid(), "Hall", HallType.Studio, 20, 300m);
        var section = new Section(hall.SportTypeId, hall.Id, null, "Section", SkillLevel.Beginner, ageCategory, places, 200m);
        return (hall, section);
    }

    private static TimeSlot WithNavigation(TimeSlot slot, Hall hall, Section? section)
    {
        typeof(TimeSlot).GetProperty(nameof(TimeSlot.Hall))!.SetValue(slot, hall);
        typeof(TimeSlot).GetProperty(nameof(TimeSlot.Section))!.SetValue(slot, section);
        return slot;
    }

    [Fact]
    public async Task SlotAvailability_RejectsStartedFullAndInactiveSlots()
    {
        var handler = new SlotAvailabilityHandler();
        var user = new User("a@test.com", "hash", "User");
        var (hall, section) = CreateSection(places: 1);

        var started = WithNavigation(TimeSlot.ForSection(section, Now.AddMinutes(-5), Now.AddHours(1)), hall, section);
        var full = WithNavigation(TimeSlot.ForSection(section, Now.AddDays(1), Now.AddDays(1).AddHours(1)), hall, section);
        full.Reserve();

        var startedError = await Assert.ThrowsAsync<BookingRejectedException>(() => handler.HandleAsync(new(user, started, Now), default));
        var fullError = await Assert.ThrowsAsync<BookingRejectedException>(() => handler.HandleAsync(new(user, full, Now), default));
        Assert.Equal("slot_started", startedError.Code);
        Assert.Equal("slot_full", fullError.Code);

        section.Deactivate();
        var inactive = WithNavigation(TimeSlot.ForSection(section, Now.AddDays(2), Now.AddDays(2).AddHours(1)), hall, section);
        var inactiveError = await Assert.ThrowsAsync<BookingRejectedException>(() => handler.HandleAsync(new(user, inactive, Now), default));
        Assert.Equal("slot_inactive", inactiveError.Code);
    }

    [Theory]
    [InlineData(AgeCategory.Kids, 2018, true)]
    [InlineData(AgeCategory.Kids, 1995, false)]
    [InlineData(AgeCategory.Teens, 2011, true)]
    [InlineData(AgeCategory.Adults, 2015, false)]
    [InlineData(AgeCategory.Seniors, 1950, true)]
    [InlineData(AgeCategory.Seniors, 1990, false)]
    public async Task AgeRestriction_ChecksSectionCategory(AgeCategory category, int birthYear, bool allowed)
    {
        var handler = new AgeRestrictionHandler(new FakeClock(Now));
        var user = new User("a@test.com", "hash", "User");
        user.UpdateProfile("User", null, new DateOnly(birthYear, 1, 1), null);
        var (hall, section) = CreateSection(category);
        var slot = WithNavigation(TimeSlot.ForSection(section, Now.AddDays(1), Now.AddDays(1).AddHours(1)), hall, section);

        var action = () => handler.HandleAsync(new(user, slot, Now), default);

        if (allowed)
        {
            await action();
        }
        else
        {
            Assert.Equal("age_mismatch", (await Assert.ThrowsAsync<BookingRejectedException>(action)).Code);
        }
    }

    [Fact]
    public async Task AgeRestriction_SkipsUsersWithoutBirthDate()
    {
        var handler = new AgeRestrictionHandler(new FakeClock(Now));
        var (hall, section) = CreateSection(AgeCategory.Kids);
        var slot = WithNavigation(TimeSlot.ForSection(section, Now.AddDays(1), Now.AddDays(1).AddHours(1)), hall, section);

        await handler.HandleAsync(new(new User("a@test.com", "hash", "User"), slot, Now), default);
    }

    [Fact]
    public async Task Chain_StopsAtFirstFailingHandler()
    {
        var calls = new List<string>();
        var first = new RecordingHandler("first", calls, fail: false);
        var second = new RecordingHandler("second", calls, fail: true);
        var third = new RecordingHandler("third", calls, fail: false);
        first.SetNext(second).SetNext(third);
        var (hall, section) = CreateSection();
        var slot = WithNavigation(TimeSlot.ForSection(section, Now.AddDays(1), Now.AddDays(1).AddHours(1)), hall, section);

        await Assert.ThrowsAsync<BookingRejectedException>(() => first.HandleAsync(new(new User("a@test.com", "h", "U"), slot, Now), default));

        Assert.Equal(["first", "second"], calls);
    }

    [Fact]
    public void Builder_CreatesPendingBookingWithQuote()
    {
        var user = new User("a@test.com", "hash", "User");
        var (hall, section) = CreateSection();
        var slot = TimeSlot.ForSection(section, Now.AddDays(1), Now.AddDays(1).AddHours(1));
        var promotionId = Guid.NewGuid();

        var booking = new BookingBuilder()
            .ForUser(user)
            .ForSlot(slot)
            .WithPrice(new PriceQuote(200m, [new PriceAdjustment("promotion", "Promo", 30m)], promotionId))
            .WithNotes("  first visit  ")
            .CreatedAt(Now)
            .Build();

        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Equal(BookingType.Section, booking.Type);
        Assert.Equal(170m, booking.FinalPrice);
        Assert.Equal(promotionId, booking.PromotionId);
        Assert.Equal("first visit", booking.Notes);
    }

    [Fact]
    public void Builder_WithoutRequiredParts_Throws()
    {
        Assert.Throws<DomainException>(() => new BookingBuilder().ForUser(new User("a@test.com", "h", "U")).Build());
    }

    private sealed class RecordingHandler(string name, List<string> calls, bool fail) : BookingValidationHandler
    {
        protected override Task CheckAsync(BookingValidationContext context, CancellationToken cancellationToken)
        {
            calls.Add(name);
            return fail ? throw Reject(name, name) : Task.CompletedTask;
        }
    }
}
