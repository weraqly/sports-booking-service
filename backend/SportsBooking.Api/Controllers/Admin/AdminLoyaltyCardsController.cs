using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Loyalty;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/loyalty-cards")]
public class AdminLoyaltyCardsController(ILoyaltyService loyalty) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<AdminLoyaltyCardDto>> List([FromQuery] LoyaltyCardFilter filter, CancellationToken cancellationToken) =>
        loyalty.ListCardsAsync(filter, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<LoyaltyCardDto> Get(Guid id, CancellationToken cancellationToken) => loyalty.GetCardAsync(id, cancellationToken);

    [HttpPut("{id:guid}/type")]
    public Task<LoyaltyCardDto> ChangeType(Guid id, ChangeCardTypeRequest request, CancellationToken cancellationToken) =>
        loyalty.ChangeTypeAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/bonus")]
    public Task<LoyaltyCardDto> Adjust(Guid id, AdjustBonusRequest request, CancellationToken cancellationToken) =>
        loyalty.AdjustAsync(id, request, cancellationToken);
}
