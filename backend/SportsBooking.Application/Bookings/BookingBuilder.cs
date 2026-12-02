using SportsBooking.Application.Bookings.Pricing;
using SportsBooking.Domain.Common;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Bookings;

public sealed class BookingBuilder
{
    private Guid? _userId;
    private TimeSlot? _slot;
    private PriceQuote? _quote;
    private string? _notes;
    private DateTime? _createdAt;

    public BookingBuilder ForUser(User user)
    {
        _userId = user.Id;
        return this;
    }

    public BookingBuilder ForSlot(TimeSlot slot)
    {
        _slot = slot;
        return this;
    }

    public BookingBuilder WithPrice(PriceQuote quote)
    {
        _quote = quote;
        return this;
    }

    public BookingBuilder WithNotes(string? notes)
    {
        _notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        return this;
    }

    public BookingBuilder CreatedAt(DateTime createdAt)
    {
        _createdAt = createdAt;
        return this;
    }

    public Booking Build()
    {
        if (_userId is not { } userId || _slot is null || _quote is null || _createdAt is not { } createdAt)
        {
            throw new DomainException("A booking requires a user, a time slot, a price and a creation time.");
        }

        return new Booking(
            userId,
            _slot.Id,
            _slot.BookingType,
            _quote.BasePrice,
            _quote.DiscountAmount,
            _quote.MembershipId,
            _quote.PromotionId,
            _notes,
            createdAt,
            _quote.BonusPointsUsed);
    }
}
