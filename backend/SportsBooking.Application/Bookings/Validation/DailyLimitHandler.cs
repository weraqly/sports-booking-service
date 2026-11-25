using Microsoft.Extensions.Options;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Time;

namespace SportsBooking.Application.Bookings.Validation;

public sealed class DailyLimitHandler(IBookingRepository bookings, IDateTimeProvider clock, IOptions<BookingOptions> options) : BookingValidationHandler
{
    protected override async Task CheckAsync(BookingValidationContext context, CancellationToken cancellationToken)
    {
        var limit = options.Value.MaxActiveBookingsPerDay;
        var localDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(context.Slot.StartsAt, clock.LocalTimeZone));
        var dayStart = clock.ToUtc(localDate, TimeOnly.MinValue);
        var dayEnd = clock.ToUtc(localDate.AddDays(1), TimeOnly.MinValue);

        if (await bookings.CountActiveForUserBetweenAsync(context.User.Id, dayStart, dayEnd, cancellationToken) >= limit)
        {
            throw Reject("daily_limit", $"You can have at most {limit} active bookings per day.");
        }
    }
}
