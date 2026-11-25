using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Application.Bookings;

namespace SportsBooking.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/bookings")]
public class BookingsController(IBookingFacade bookings) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<BookingDto>> List([FromQuery] BookingFilter filter, CancellationToken cancellationToken) =>
        bookings.ListMineAsync(filter, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<BookingDto> Get(Guid id, CancellationToken cancellationToken) =>
        bookings.GetAsync(id, cancellationToken);

    [HttpPost]
    [ProducesResponseType<BookingDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookingDto>> Create(CreateBookingRequest request, CancellationToken cancellationToken)
    {
        var booking = await bookings.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = booking.Id }, booking);
    }

    [HttpPost("{id:guid}/confirm")]
    public Task<BookingDto> Confirm(Guid id, CancellationToken cancellationToken) =>
        bookings.ConfirmAsync(id, cancellationToken);

    [HttpPost("{id:guid}/cancel")]
    public Task<BookingDto> Cancel(Guid id, CancelBookingRequest request, CancellationToken cancellationToken) =>
        bookings.CancelAsync(id, request, cancellationToken);
}
