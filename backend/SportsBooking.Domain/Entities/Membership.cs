using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Domain.Entities;

public class Membership : AggregateRoot
{
    private Membership()
    {
    }

    public Membership(
        Guid userId,
        MembershipType type,
        string title,
        DateTime startsAt,
        DateTime expiresAt,
        int? visitsLeft,
        decimal price,
        string? companyName = null)
    {
        Guard.Range(startsAt, expiresAt, "Membership");

        if (visitsLeft is < 0)
        {
            throw new DomainException("Visits cannot be negative.");
        }

        if (type == MembershipType.Corporate && string.IsNullOrWhiteSpace(companyName))
        {
            throw new DomainException("Corporate membership requires a company name.");
        }

        UserId = userId;
        Type = type;
        Title = Guard.NotEmpty(title, nameof(Title));
        StartsAt = startsAt;
        ExpiresAt = expiresAt;
        VisitsLeft = visitsLeft;
        Price = Guard.NotNegative(price, nameof(Price));
        CompanyName = companyName;
    }

    public Guid UserId { get; private set; }
    public MembershipType Type { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public DateTime StartsAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public int? VisitsLeft { get; private set; }
    public decimal Price { get; private set; }
    public string? CompanyName { get; private set; }
    public bool IsPaid { get; private set; }
    public bool IsCancelled { get; private set; }

    public User? User { get; private set; }

    public bool IsUnlimited => VisitsLeft is null;

    public bool IsValidAt(DateTime moment) =>
        IsPaid
        && !IsCancelled
        && moment >= StartsAt
        && moment <= ExpiresAt
        && (IsUnlimited || VisitsLeft > 0);

    public void MarkPaid()
    {
        if (IsPaid)
        {
            return;
        }

        IsPaid = true;
        AddDomainEvent(new MembershipPaidEvent(Id, UserId, Type));
    }

    public void UseVisit(DateTime moment)
    {
        if (!IsValidAt(moment))
        {
            throw new DomainException("Membership is not valid for this date.");
        }

        if (!IsUnlimited)
        {
            VisitsLeft--;
        }
    }

    public void ReturnVisit()
    {
        if (!IsUnlimited)
        {
            VisitsLeft++;
        }
    }

    public void Cancel() => IsCancelled = true;
}
