using Microsoft.Extensions.Options;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Application.Bookings.Pricing;
using SportsBooking.Application.Bookings.Validation;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Bookings;

public class BookingFacade(
    IUserRepository users,
    ITimeSlotRepository timeSlots,
    IBookingRepository bookings,
    IBookingValidationChain validationChain,
    IBookingPriceCalculator priceCalculator,
    IBookingQueries queries,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock,
    IOptions<BookingOptions> options) : IBookingFacade
{
    public async Task<BookingDto> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.RequiredId;
        var user = await users.GetByIdAsync(userId, cancellationToken) ?? throw new NotFoundException(nameof(User), userId);
        var slot = await timeSlots.GetWithDetailsAsync(request.TimeSlotId, cancellationToken)
            ?? throw new ValidationException(nameof(request.TimeSlotId), "The time slot does not exist.");

        var context = new BookingValidationContext(user, slot, clock.UtcNow);
        await validationChain.ValidateAsync(context, cancellationToken);
        var quote = await priceCalculator.CalculateAsync(context, cancellationToken);

        var booking = new BookingBuilder()
            .ForUser(user)
            .ForSlot(slot)
            .WithPrice(quote)
            .WithNotes(request.Notes)
            .CreatedAt(context.Now)
            .Build();

        slot.Reserve();
        await bookings.AddAsync(booking, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await queries.GetAsync(booking.Id, userId, cancellationToken);
    }

    public async Task<BookingDto> ConfirmAsync(Guid bookingId, CancellationToken cancellationToken = default)
    {
        var booking = await LoadOwnAsync(bookingId, cancellationToken);

        if (booking.TimeSlot!.IsInPast(clock.UtcNow))
        {
            throw new BookingRejectedException("slot_started", "This time slot has already started.");
        }

        booking.Confirm(clock.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetAsync(bookingId, booking.UserId, cancellationToken);
    }

    public async Task<BookingDto> CancelAsync(Guid bookingId, CancelBookingRequest request, CancellationToken cancellationToken = default)
    {
        var booking = currentUser.IsAdmin
            ? await LoadAnyAsync(bookingId, cancellationToken)
            : await LoadOwnAsync(bookingId, cancellationToken);

        var now = clock.UtcNow;

        if (!currentUser.IsAdmin && booking.TimeSlot!.StartsAt <= now.AddHours(options.Value.CancellationDeadlineHours))
        {
            throw new BookingRejectedException(
                "cancellation_deadline",
                $"A booking can be cancelled no later than {options.Value.CancellationDeadlineHours} hours before the start.");
        }

        booking.Cancel(now, request.Reason);
        booking.TimeSlot!.Release();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetAsync(bookingId, null, cancellationToken);
    }

    public async Task<BookingDto> CompleteAsync(Guid bookingId, CancellationToken cancellationToken = default)
    {
        var booking = await LoadAnyAsync(bookingId, cancellationToken);
        booking.Complete(clock.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetAsync(bookingId, null, cancellationToken);
    }

    public Task<BookingDto> GetAsync(Guid bookingId, CancellationToken cancellationToken = default) =>
        queries.GetAsync(bookingId, currentUser.IsAdmin ? null : currentUser.RequiredId, cancellationToken);

    public Task<IReadOnlyList<BookingDto>> ListMineAsync(BookingFilter filter, CancellationToken cancellationToken = default) =>
        queries.ListAsync(filter with { UserId = currentUser.RequiredId }, cancellationToken);

    public Task<IReadOnlyList<BookingDto>> ListAllAsync(BookingFilter filter, CancellationToken cancellationToken = default) =>
        queries.ListAsync(filter, cancellationToken);

    private async Task<Booking> LoadOwnAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        var booking = await LoadAnyAsync(bookingId, cancellationToken);
        return booking.UserId == currentUser.RequiredId ? booking : throw new NotFoundException(nameof(Booking), bookingId);
    }

    private async Task<Booking> LoadAnyAsync(Guid bookingId, CancellationToken cancellationToken) =>
        await bookings.GetWithSlotAsync(bookingId, cancellationToken) ?? throw new NotFoundException(nameof(Booking), bookingId);
}
