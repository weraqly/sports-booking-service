using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Memberships.Factories;

public abstract class MembershipFactory(MembershipPlanOptions plan)
{
    protected MembershipPlanOptions Plan { get; } = plan;

    public abstract MembershipType Type { get; }

    public virtual bool RequiresCompany => false;

    public Membership Create(Guid userId, DateTime startsAt, string? companyName) =>
        CreateMembership(userId, startsAt, startsAt.AddDays(Plan.ValidDays), companyName?.Trim());

    public MembershipPlanDto Describe() =>
        new(Type, Plan.Title, Plan.Description, Plan.Price, Plan.ValidDays, Plan.Visits, RequiresCompany);

    protected abstract Membership CreateMembership(Guid userId, DateTime startsAt, DateTime expiresAt, string? companyName);
}
