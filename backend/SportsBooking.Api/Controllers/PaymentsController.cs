using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Application.Payments;

namespace SportsBooking.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/payments")]
public class PaymentsController(IPaymentService payments) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<PaymentDto>> Mine(CancellationToken cancellationToken) =>
        payments.ListMineAsync(cancellationToken);
}
