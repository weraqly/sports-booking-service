using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Abstractions.Persistence;

public interface IMembershipRepository : IRepository<Membership>
{
    Task<IReadOnlyList<Membership>> ListValidForUserAsync(Guid userId, DateTime moment, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Membership>> ListForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
