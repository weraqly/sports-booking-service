using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Memberships.Factories;

public sealed class CorporateMembershipFactory(MembershipPlanOptions plan) : MembershipFactory(plan)
{
    public override MembershipType Type => MembershipType.Corporate;

    public override bool RequiresCompany => true;

    protected override Membership CreateMembership(Guid userId, DateTime startsAt, DateTime expiresAt, string? companyName) =>
        new(userId, Type, $"{Plan.Title} ({companyName})", startsAt, expiresAt, Plan.Visits, Plan.Price, companyName);
}
