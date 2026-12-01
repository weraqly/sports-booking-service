using Microsoft.EntityFrameworkCore;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Persistence.Repositories;

public class LoyaltyCardRepository(AppDbContext context) : Repository<LoyaltyCard>(context), ILoyaltyCardRepository
{
    public async Task<LoyaltyCard?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Set.Local.FirstOrDefault(c => c.UserId == userId)
        ?? await Set.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
}
