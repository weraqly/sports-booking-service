using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Application.Memberships.Factories;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Memberships;

public interface IMembershipService
{
    IReadOnlyList<MembershipPlanDto> ListPlans();
    Task<IReadOnlyList<MembershipDto>> ListMineAsync(CancellationToken cancellationToken = default);
    Task<MembershipDto> PurchaseAsync(PurchaseMembershipRequest request, CancellationToken cancellationToken = default);
    Task<MembershipDto> CancelAsync(Guid membershipId, CancellationToken cancellationToken = default);
}

public class MembershipService(
    IMembershipFactoryProvider factories,
    IMembershipRepository memberships,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IMembershipService
{
    public IReadOnlyList<MembershipPlanDto> ListPlans() => factories.All.Select(f => f.Describe()).ToList();

    public async Task<IReadOnlyList<MembershipDto>> ListMineAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var list = await memberships.ListForUserAsync(currentUser.RequiredId, cancellationToken);
        return list.Select(m => m.ToDto(now)).ToList();
    }

    public async Task<MembershipDto> PurchaseAsync(PurchaseMembershipRequest request, CancellationToken cancellationToken = default)
    {
        var factory = factories.Get(request.Type);
        var today = clock.LocalToday;
        var startsOn = request.StartsOn ?? today;

        if (startsOn < today)
        {
            throw new ValidationException(nameof(request.StartsOn), "A membership cannot start in the past.");
        }

        if (factory.RequiresCompany && string.IsNullOrWhiteSpace(request.CompanyName))
        {
            throw new ValidationException(nameof(request.CompanyName), "A corporate membership requires a company name.");
        }

        var membership = factory.Create(currentUser.RequiredId, clock.ToUtc(startsOn, TimeOnly.MinValue), request.CompanyName);
        await memberships.AddAsync(membership, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return membership.ToDto(clock.UtcNow);
    }

    public async Task<MembershipDto> CancelAsync(Guid membershipId, CancellationToken cancellationToken = default)
    {
        var membership = await memberships.GetByIdAsync(membershipId, cancellationToken);

        if (membership is null || membership.UserId != currentUser.RequiredId)
        {
            throw new NotFoundException(nameof(Membership), membershipId);
        }

        if (membership.IsPaid)
        {
            throw new ConflictException("A paid membership cannot be cancelled online. Please contact the administrator.");
        }

        membership.Cancel();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return membership.ToDto(clock.UtcNow);
    }
}
