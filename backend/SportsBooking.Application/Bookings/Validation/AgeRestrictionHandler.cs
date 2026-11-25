using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Domain.Common;

namespace SportsBooking.Application.Bookings.Validation;

public sealed class AgeRestrictionHandler(IDateTimeProvider clock) : BookingValidationHandler
{
    protected override Task CheckAsync(BookingValidationContext context, CancellationToken cancellationToken)
    {
        if (context.Slot.Section is not { } section)
        {
            return Task.CompletedTask;
        }

        var slotDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(context.Slot.StartsAt, clock.LocalTimeZone));

        if (context.User.AgeAt(slotDate) is { } age && !AgeCategoryRules.Allows(section.AgeCategory, age))
        {
            throw Reject("age_mismatch", $"The section is intended for the {section.AgeCategory} age category.");
        }

        return Task.CompletedTask;
    }
}
