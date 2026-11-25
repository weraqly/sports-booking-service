namespace SportsBooking.Application.Bookings.Validation;

public interface IBookingValidationChain
{
    Task ValidateAsync(BookingValidationContext context, CancellationToken cancellationToken = default);
}

public sealed class BookingValidationChain : IBookingValidationChain
{
    private readonly IBookingValidationHandler _head;

    public BookingValidationChain(
        SlotAvailabilityHandler slotAvailability,
        DuplicateBookingHandler duplicateBooking,
        AgeRestrictionHandler ageRestriction,
        DailyLimitHandler dailyLimit)
    {
        _head = slotAvailability;
        slotAvailability
            .SetNext(duplicateBooking)
            .SetNext(ageRestriction)
            .SetNext(dailyLimit);
    }

    public Task ValidateAsync(BookingValidationContext context, CancellationToken cancellationToken = default) =>
        _head.HandleAsync(context, cancellationToken);
}
