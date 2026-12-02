using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Bookings.Pricing;

public sealed record PricingContext(
    User User,
    TimeSlot Slot,
    LoyaltyCardType CardType,
    DateTime Now,
    int BonusBalance = 0,
    int BonusPointsRequested = 0);
