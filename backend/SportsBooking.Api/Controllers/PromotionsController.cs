using Microsoft.AspNetCore.Mvc;
using SportsBooking.Application.Promotions;

namespace SportsBooking.Api.Controllers;

[ApiController]
[Route("api/promotions")]
public class PromotionsController(IPromotionService promotions) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<PromotionDto>> Current(CancellationToken cancellationToken) => promotions.ListCurrentAsync(cancellationToken);
}
