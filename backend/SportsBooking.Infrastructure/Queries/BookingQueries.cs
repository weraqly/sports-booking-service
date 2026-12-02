using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;
using SportsBooking.Infrastructure.Persistence;

namespace SportsBooking.Infrastructure.Queries;

public class BookingQueries(AppDbContext context, IDateTimeProvider clock, IOptions<BookingOptions> options) : IBookingQueries
{
    public async Task<BookingDto> GetAsync(Guid id, Guid? ownerId, CancellationToken cancellationToken = default)
    {
        var query = context.Bookings.AsNoTracking().Where(b => b.Id == id);

        if (ownerId is { } userId)
        {
            query = query.Where(b => b.UserId == userId);
        }

        var rows = await ProjectAsync(query, cancellationToken);
        return rows.FirstOrDefault() ?? throw new NotFoundException(nameof(Booking), id);
    }

    public async Task<IReadOnlyList<BookingDto>> ListAsync(BookingFilter filter, CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var query = context.Bookings.AsNoTracking();

        if (filter.UserId is { } userId)
        {
            query = query.Where(b => b.UserId == userId);
        }

        if (filter.Status is { } status)
        {
            query = query.Where(b => b.Status == status);
        }

        if (filter.Upcoming == true)
        {
            query = query.Where(b => b.TimeSlot!.StartsAt > now
                && (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed));
        }
        else if (filter.Upcoming == false)
        {
            query = query.Where(b => b.TimeSlot!.StartsAt <= now
                || b.Status == BookingStatus.Cancelled
                || b.Status == BookingStatus.Completed);
        }

        if (filter.From is { } from)
        {
            query = query.Where(b => b.TimeSlot!.StartsAt >= from);
        }

        if (filter.To is { } to)
        {
            query = query.Where(b => b.TimeSlot!.StartsAt < to);
        }

        return await ProjectAsync(query, cancellationToken);
    }

    private async Task<List<BookingDto>> ProjectAsync(IQueryable<Booking> query, CancellationToken cancellationToken)
    {
        var cancelDeadline = clock.UtcNow.AddHours(options.Value.CancellationDeadlineHours);

        var rows = await query
            .OrderByDescending(b => b.TimeSlot!.StartsAt)
            .Select(b => new
            {
                b.Id,
                b.UserId,
                UserFullName = b.User!.FullName,
                UserEmail = b.User.Email,
                b.Status,
                b.Type,
                b.BasePrice,
                b.DiscountAmount,
                b.FinalPrice,
                b.MembershipId,
                b.PromotionId,
                b.BonusPointsEarned,
                b.BonusPointsUsed,
                b.Notes,
                b.CancellationReason,
                b.CreatedAt,
                b.ConfirmedAt,
                b.CancelledAt,
                b.CompletedAt,
                b.TimeSlotId
            })
            .ToListAsync(cancellationToken);

        var slotIds = rows.Select(r => r.TimeSlotId).Distinct().ToList();
        var slots = await context.TimeSlots.AsNoTracking()
            .Where(t => slotIds.Contains(t.Id))
            .Select(CatalogProjections.TimeSlot)
            .ToDictionaryAsync(t => t.Id, cancellationToken);

        return rows.Select(r =>
        {
            var slot = slots[r.TimeSlotId];
            var canCancel = r.Status is BookingStatus.Pending or BookingStatus.Confirmed && slot.StartsAt > cancelDeadline;

            return new BookingDto(
                r.Id,
                r.UserId,
                r.UserFullName,
                r.UserEmail,
                r.Status,
                r.Type,
                r.BasePrice,
                r.DiscountAmount,
                r.FinalPrice,
                r.MembershipId,
                r.PromotionId,
                r.BonusPointsEarned,
                r.BonusPointsUsed,
                r.Notes,
                r.CancellationReason,
                r.CreatedAt,
                r.ConfirmedAt,
                r.CancelledAt,
                r.CompletedAt,
                canCancel,
                slot);
        }).ToList();
    }
}
