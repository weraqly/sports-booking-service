namespace SportsBooking.Application.Bookings.Validation;

public sealed class SlotAvailabilityHandler : BookingValidationHandler
{
    protected override Task CheckAsync(BookingValidationContext context, CancellationToken cancellationToken)
    {
        var slot = context.Slot;

        if (slot.Hall is { IsActive: false } || slot.Section is { IsActive: false })
        {
            throw Reject("slot_inactive", "This hall or section is not available for booking.");
        }

        if (slot.IsInPast(context.Now))
        {
            throw Reject("slot_started", "This time slot has already started.");
        }

        if (!slot.HasFreePlaces)
        {
            throw Reject("slot_full", "There are no free places left in this time slot.");
        }

        return Task.CompletedTask;
    }
}
