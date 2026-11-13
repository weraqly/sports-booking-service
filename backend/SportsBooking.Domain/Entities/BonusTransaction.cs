using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Entities;

public class BonusTransaction : Entity
{
    private BonusTransaction()
    {
    }

    internal BonusTransaction(
        Guid loyaltyCardId,
        int points,
        BonusTransactionType type,
        string description,
        DateTime createdAt,
        Guid? bookingId)
    {
        LoyaltyCardId = loyaltyCardId;
        Points = points;
        Type = type;
        Description = Guard.NotEmpty(description, nameof(Description));
        CreatedAt = createdAt;
        BookingId = bookingId;
    }

    public Guid LoyaltyCardId { get; private set; }
    public Guid? BookingId { get; private set; }
    public int Points { get; private set; }
    public BonusTransactionType Type { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
}
