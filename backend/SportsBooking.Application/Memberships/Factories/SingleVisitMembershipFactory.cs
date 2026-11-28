using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Memberships.Factories;

public sealed class SingleVisitMembershipFactory(MembershipPlanOptions plan) : MembershipFactory(plan)
{
    public override MembershipType Type => MembershipType.Single;

    protected override Membership CreateMembership(Guid userId, DateTime startsAt, DateTime expiresAt, string? companyName) =>
        new(userId, Type, Plan.Title, startsAt, expiresAt, Plan.Visits ?? 1, Plan.Price);
}
