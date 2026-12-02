using SportsBooking.Domain.Common;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Tests.Domain;

public class LoyaltyCardTests
{
    private static readonly DateTime Now = new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Operations_KeepBalanceAndHistoryConsistent()
    {
        var card = new LoyaltyCard(Guid.NewGuid(), "SB-1", LoyaltyCardType.Standard, Now);

        card.Accrue(100, "Accrual", Now);
        card.Redeem(40, "Redeem", Now);
        card.Refund(40, "Refund", Now);
        card.Adjust(-10, "Fix", Now);

        Assert.Equal(90, card.BonusBalance);
        Assert.Equal(100, card.TotalEarned);
        Assert.Equal(90, card.Transactions.Sum(t => t.Points));
        Assert.Throws<DomainException>(() => card.Redeem(91, "Too much", Now));
        Assert.Throws<DomainException>(() => card.Adjust(-91, "Too much", Now));
        Assert.Throws<DomainException>(() => card.Adjust(0, "Zero", Now));
    }

    [Fact]
    public void Events_AreRaisedForAccrualAndTypeChange()
    {
        var card = new LoyaltyCard(Guid.NewGuid(), "SB-2", LoyaltyCardType.Standard, Now);

        card.Accrue(10, "Accrual", Now);
        card.ChangeType(LoyaltyCardType.Standard);
        card.ChangeType(LoyaltyCardType.Premium);

        Assert.Collection(card.DomainEvents,
            e => Assert.Equal(10, Assert.IsType<BonusPointsAccruedEvent>(e).Points),
            e => Assert.Equal(LoyaltyCardType.Premium, Assert.IsType<LoyaltyCardUpgradedEvent>(e).To));
    }

    [Fact]
    public void NewUserAndPaidMembership_RaiseEvents()
    {
        var user = new User("event@test.com", "hash", "User");
        var membership = new Membership(user.Id, MembershipType.Monthly, "Monthly", Now, Now.AddDays(30), null, 100m);

        membership.MarkPaid();
        membership.MarkPaid();

        Assert.IsType<UserRegisteredEvent>(Assert.Single(user.DomainEvents));
        Assert.IsType<MembershipPaidEvent>(Assert.Single(membership.DomainEvents));
    }
}
