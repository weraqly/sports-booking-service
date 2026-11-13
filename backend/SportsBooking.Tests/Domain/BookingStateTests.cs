using SportsBooking.Domain.Bookings.States;
using SportsBooking.Domain.Common;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Tests.Domain;

public class BookingStateTests
{
    private static readonly DateTime Now = new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);

    private static Booking CreateBooking(decimal price = 200m, decimal discount = 0m) =>
        new(Guid.NewGuid(), Guid.NewGuid(), BookingType.Section, price, discount, null, null, null, Now);

    [Fact]
    public void NewBooking_IsPending_AndRaisesCreatedEvent()
    {
        var booking = CreateBooking();

        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.IsType<PendingState>(booking.State);
        Assert.Contains(booking.DomainEvents, e => e is BookingCreatedEvent);
    }

    [Fact]
    public void Confirm_FromPending_MovesToConfirmed()
    {
        var booking = CreateBooking();

        booking.Confirm(Now);

        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.Equal(Now, booking.ConfirmedAt);
        Assert.Contains(booking.DomainEvents, e => e is BookingConfirmedEvent);
    }

    [Fact]
    public void Complete_FromConfirmed_MovesToCompleted()
    {
        var booking = CreateBooking();
        booking.Confirm(Now);

        booking.Complete(Now.AddHours(2));

        Assert.Equal(BookingStatus.Completed, booking.Status);
        Assert.IsType<CompletedState>(booking.State);
    }

    [Fact]
    public void Cancel_FromConfirmed_StoresReason()
    {
        var booking = CreateBooking();
        booking.Confirm(Now);

        booking.Cancel(Now, "ill");

        Assert.Equal(BookingStatus.Cancelled, booking.Status);
        Assert.Equal("ill", booking.CancellationReason);
        Assert.Contains(booking.DomainEvents, e => e is BookingCancelledEvent);
    }

    [Fact]
    public void Complete_FromPending_Throws()
    {
        var booking = CreateBooking();

        Assert.Throws<DomainException>(() => booking.Complete(Now));
    }

    [Fact]
    public void AnyAction_FromCancelled_Throws()
    {
        var booking = CreateBooking();
        booking.Cancel(Now);

        Assert.False(booking.CanBeCancelled);
        Assert.Throws<DomainException>(() => booking.Confirm(Now));
        Assert.Throws<DomainException>(() => booking.Cancel(Now));
        Assert.Throws<DomainException>(() => booking.Complete(Now));
    }

    [Fact]
    public void Discount_CannotExceedBasePrice()
    {
        var booking = CreateBooking(price: 100m, discount: 150m);

        Assert.Equal(100m, booking.DiscountAmount);
        Assert.Equal(0m, booking.FinalPrice);
    }
}
