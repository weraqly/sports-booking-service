using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Catalog.Admin;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Promotions;

public interface IPromotionService
{
    Task<IReadOnlyList<PromotionDto>> ListCurrentAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PromotionDto>> ListAsync(PromotionFilter filter, CancellationToken cancellationToken = default);
    Task<PromotionDto> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PromotionDto> CreateAsync(PromotionRequest request, CancellationToken cancellationToken = default);
    Task<PromotionDto> UpdateAsync(Guid id, PromotionRequest request, CancellationToken cancellationToken = default);
    Task<PromotionDto> SetActiveAsync(Guid id, bool isActive, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class PromotionService(
    IRepository<Promotion> promotions,
    IRepository<SportType> sportTypes,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock) : IPromotionService
{
    public async Task<IReadOnlyList<PromotionDto>> ListCurrentAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var list = await promotions.ListAsync(p => p.IsActive && p.EndsAt >= now, cancellationToken);
        return await MapAsync(list.OrderBy(p => p.StartsAt), cancellationToken);
    }

    public async Task<IReadOnlyList<PromotionDto>> ListAsync(PromotionFilter filter, CancellationToken cancellationToken = default)
    {
        var list = await promotions.ListAsync(
            p => (filter.IsActive == null || p.IsActive == filter.IsActive) && (filter.SportTypeId == null || p.SportTypeId == filter.SportTypeId),
            cancellationToken);
        return await MapAsync(list.OrderByDescending(p => p.StartsAt), cancellationToken);
    }

    public async Task<PromotionDto> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        (await MapAsync([await ReferenceGuard.FindAsync(promotions, id, cancellationToken)], cancellationToken))[0];

    public async Task<PromotionDto> CreateAsync(PromotionRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(request, cancellationToken);
        var promotion = new Promotion(request.Title.Trim(), request.Description.Trim(), request.DiscountPercent,
            ToUtc(request.StartsAt), ToUtc(request.EndsAt), request.SportTypeId);
        await promotions.AddAsync(promotion, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetAsync(promotion.Id, cancellationToken);
    }

    public async Task<PromotionDto> UpdateAsync(Guid id, PromotionRequest request, CancellationToken cancellationToken = default)
    {
        var promotion = await ReferenceGuard.FindAsync(promotions, id, cancellationToken);
        await ValidateAsync(request, cancellationToken);
        promotion.Update(request.Title.Trim(), request.Description.Trim(), request.DiscountPercent,
            ToUtc(request.StartsAt), ToUtc(request.EndsAt), request.SportTypeId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    public async Task<PromotionDto> SetActiveAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        var promotion = await ReferenceGuard.FindAsync(promotions, id, cancellationToken);

        if (isActive)
        {
            promotion.Activate();
        }
        else
        {
            promotion.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var promotion = await ReferenceGuard.FindAsync(promotions, id, cancellationToken);
        promotions.Remove(promotion);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateAsync(PromotionRequest request, CancellationToken cancellationToken)
    {
        if (request.EndsAt <= request.StartsAt)
        {
            throw new ValidationException(nameof(request.EndsAt), "The promotion must end after it starts.");
        }

        if (request.SportTypeId is { } sportTypeId)
        {
            await ReferenceGuard.EnsureExistsAsync(sportTypes, sportTypeId, nameof(request.SportTypeId), cancellationToken);
        }
    }

    private static DateTime ToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    private async Task<IReadOnlyList<PromotionDto>> MapAsync(IEnumerable<Promotion> source, CancellationToken cancellationToken)
    {
        var list = source.ToList();
        var ids = list.Where(p => p.SportTypeId != null).Select(p => p.SportTypeId!.Value).ToHashSet();
        var names = ids.Count == 0
            ? new Dictionary<Guid, string>()
            : (await sportTypes.ListAsync(s => ids.Contains(s.Id), cancellationToken)).ToDictionary(s => s.Id, s => s.Name);
        var now = clock.UtcNow;

        return list.Select(p => new PromotionDto(
            p.Id, p.Title, p.Description, p.DiscountPercent, p.StartsAt, p.EndsAt, p.SportTypeId,
            p.SportTypeId is { } sid && names.TryGetValue(sid, out var name) ? name : null,
            p.IsActive, p.IsActive && p.StartsAt <= now && p.EndsAt >= now)).ToList();
    }
}
