using Microsoft.EntityFrameworkCore;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Repositories;

public class MembershipRepository(AppDbContext context) : Repository<Membership>(context), IMembershipRepository
{
    public async Task<IReadOnlyList<Membership>> ListValidForUserAsync(Guid userId, DateTime moment, CancellationToken cancellationToken = default)
    {
        var candidates = await Set
            .Where(m => m.UserId == userId && m.IsPaid && !m.IsCancelled && m.StartsAt <= moment && m.ExpiresAt >= moment)
            .ToListAsync(cancellationToken);

        return candidates.Where(m => m.IsValidAt(moment)).ToList();
    }

    public async Task<IReadOnlyList<Membership>> ListForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await Set.Where(m => m.UserId == userId).OrderByDescending(m => m.StartsAt).ToListAsync(cancellationToken);
}
