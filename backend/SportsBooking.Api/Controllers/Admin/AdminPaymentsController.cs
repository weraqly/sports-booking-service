using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Payments;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/payments")]
public class AdminPaymentsController(IPaymentService payments) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<PaymentDto>> List([FromQuery] PaymentStatus? status, CancellationToken cancellationToken) =>
        payments.ListAllAsync(status, cancellationToken);
}
