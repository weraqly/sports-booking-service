using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Application.Memberships;
using SportsBooking.Application.Payments;

namespace SportsBooking.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/memberships")]
public class MembershipsController(IMembershipService memberships, IPaymentService payments) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("plans")]
    public IReadOnlyList<MembershipPlanDto> Plans() => memberships.ListPlans();

    [HttpGet]
    public Task<IReadOnlyList<MembershipDto>> Mine(CancellationToken cancellationToken) =>
        memberships.ListMineAsync(cancellationToken);

    [HttpPost]
    public async Task<ActionResult<MembershipDto>> Purchase(PurchaseMembershipRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await memberships.PurchaseAsync(request, cancellationToken));

    [HttpPost("{id:guid}/pay")]
    [ProducesResponseType(StatusCodes.Status402PaymentRequired)]
    public Task<MembershipPaymentResult> Pay(Guid id, PayRequest request, CancellationToken cancellationToken) =>
        payments.PayForMembershipAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/cancel")]
    public Task<MembershipDto> Cancel(Guid id, CancellationToken cancellationToken) =>
        memberships.CancelAsync(id, cancellationToken);
}
