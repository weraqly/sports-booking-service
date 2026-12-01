using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Application.Loyalty;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/loyalty")]
public class LoyaltyController(ILoyaltyService loyalty) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("benefits")]
    public IReadOnlyDictionary<LoyaltyCardType, LoyaltyBenefitsDto> Benefits() => loyalty.ListBenefits();

    [HttpGet("card")]
    public Task<LoyaltyCardDto> Card(CancellationToken cancellationToken) => loyalty.GetMyCardAsync(cancellationToken);

    [HttpGet("transactions")]
    public Task<IReadOnlyList<BonusTransactionDto>> Transactions(CancellationToken cancellationToken) =>
        loyalty.ListMyTransactionsAsync(cancellationToken);
}
