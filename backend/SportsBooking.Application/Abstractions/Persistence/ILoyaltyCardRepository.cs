using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Abstractions.Persistence;

public interface ILoyaltyCardRepository : IRepository<LoyaltyCard>
{
    Task<LoyaltyCard?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
