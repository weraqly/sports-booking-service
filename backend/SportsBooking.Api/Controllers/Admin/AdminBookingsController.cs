using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Bookings;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/bookings")]
public class AdminBookingsController(IBookingFacade bookings, IBookingLifecycleService lifecycle) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<BookingDto>> List([FromQuery] BookingFilter filter, CancellationToken cancellationToken) =>
        bookings.ListAllAsync(filter, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<BookingDto> Get(Guid id, CancellationToken cancellationToken) =>
        bookings.GetAsync(id, cancellationToken);

    [HttpPost("{id:guid}/cancel")]
    public Task<BookingDto> Cancel(Guid id, CancelBookingRequest request, CancellationToken cancellationToken) =>
        bookings.CancelAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/complete")]
    public Task<BookingDto> Complete(Guid id, CancellationToken cancellationToken) =>
        bookings.CompleteAsync(id, cancellationToken);

    [HttpPost("process-lifecycle")]
    public Task<BookingLifecycleResult> ProcessLifecycle(CancellationToken cancellationToken) =>
        lifecycle.ProcessAsync(cancellationToken);
}
