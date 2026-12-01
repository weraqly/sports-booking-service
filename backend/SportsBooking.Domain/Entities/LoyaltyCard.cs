using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Domain.Entities;

public class LoyaltyCard : AggregateRoot
{
    private readonly List<BonusTransaction> _transactions = [];

    private LoyaltyCard()
    {
    }

    public LoyaltyCard(Guid userId, string number, LoyaltyCardType type, DateTime issuedAt)
    {
        UserId = userId;
        Number = Guard.NotEmpty(number, nameof(Number));
        Type = type;
        IssuedAt = issuedAt;
    }

    public Guid UserId { get; private set; }
    public string Number { get; private set; } = string.Empty;
    public LoyaltyCardType Type { get; private set; }
    public int BonusBalance { get; private set; }
    public int TotalEarned { get; private set; }
    public DateTime IssuedAt { get; private set; }

    public User? User { get; private set; }
    public IReadOnlyCollection<BonusTransaction> Transactions => _transactions.AsReadOnly();

    public void Accrue(int points, string description, DateTime now, Guid? bookingId = null)
    {
        Guard.Positive(points, nameof(points));
        BonusBalance += points;
        TotalEarned += points;
        _transactions.Add(new BonusTransaction(Id, points, BonusTransactionType.Accrual, description, now, bookingId));
        AddDomainEvent(new BonusPointsAccruedEvent(UserId, points, BonusBalance, bookingId));
    }

    public void Redeem(int points, string description, DateTime now, Guid? bookingId = null)
    {
        Guard.Positive(points, nameof(points));

        if (points > BonusBalance)
        {
            throw new DomainException("Not enough bonus points.");
        }

        BonusBalance -= points;
        _transactions.Add(new BonusTransaction(Id, -points, BonusTransactionType.Redemption, description, now, bookingId));
    }

    public void Refund(int points, string description, DateTime now, Guid? bookingId = null)
    {
        Guard.Positive(points, nameof(points));
        BonusBalance += points;
        _transactions.Add(new BonusTransaction(Id, points, BonusTransactionType.Refund, description, now, bookingId));
    }

    public void Adjust(int points, string description, DateTime now)
    {
        if (points == 0)
        {
            throw new DomainException("Adjustment must not be zero.");
        }

        if (BonusBalance + points < 0)
        {
            throw new DomainException("Not enough bonus points.");
        }

        BonusBalance += points;
        _transactions.Add(new BonusTransaction(Id, points, BonusTransactionType.Adjustment, description, now, null));

        if (points > 0)
        {
            TotalEarned += points;
            AddDomainEvent(new BonusPointsAccruedEvent(UserId, points, BonusBalance, null));
        }
    }

    public void ChangeType(LoyaltyCardType type)
    {
        if (type == Type)
        {
            return;
        }

        var previous = Type;
        Type = type;
        AddDomainEvent(new LoyaltyCardUpgradedEvent(UserId, previous, type));
    }
}
