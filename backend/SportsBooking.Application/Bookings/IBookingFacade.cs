using SportsBooking.Application.Bookings.Pricing;

namespace SportsBooking.Application.Bookings;

public interface IBookingFacade
{
    Task<BookingDto> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken = default);
    Task<PriceQuoteDto> QuoteAsync(Guid timeSlotId, int bonusPoints = 0, CancellationToken cancellationToken = default);
    Task<BookingDto> ConfirmAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<BookingDto> CancelAsync(Guid bookingId, CancelBookingRequest request, CancellationToken cancellationToken = default);
    Task<BookingDto> CompleteAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<BookingDto> GetAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingDto>> ListMineAsync(BookingFilter filter, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingDto>> ListAllAsync(BookingFilter filter, CancellationToken cancellationToken = default);
}
