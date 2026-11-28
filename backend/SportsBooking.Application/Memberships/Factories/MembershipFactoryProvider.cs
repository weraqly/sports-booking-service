using Microsoft.Extensions.Options;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Memberships.Factories;

public interface IMembershipFactoryProvider
{
    IReadOnlyList<MembershipFactory> All { get; }
    MembershipFactory Get(MembershipType type);
}

public sealed class MembershipFactoryProvider : IMembershipFactoryProvider
{
    private readonly Dictionary<MembershipType, MembershipFactory> _factories;

    public MembershipFactoryProvider(IOptions<MembershipOptions> options)
    {
        var plans = options.Value;
        MembershipFactory[] factories =
        [
            new SingleVisitMembershipFactory(plans.Single),
            new MonthlyMembershipFactory(plans.Monthly),
            new CorporateMembershipFactory(plans.Corporate)
        ];

        _factories = factories.ToDictionary(f => f.Type);
        All = factories;
    }

    public IReadOnlyList<MembershipFactory> All { get; }

    public MembershipFactory Get(MembershipType type) =>
        _factories.TryGetValue(type, out var factory)
            ? factory
            : throw new ValidationException(nameof(type), $"Unknown membership type '{type}'.");
}
