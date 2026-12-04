using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Promotions;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/promotions")]
public class AdminPromotionsController(IPromotionService promotions) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<PromotionDto>> List([FromQuery] PromotionFilter filter, CancellationToken cancellationToken) =>
        promotions.ListAsync(filter, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<PromotionDto> Get(Guid id, CancellationToken cancellationToken) => promotions.GetAsync(id, cancellationToken);

    [HttpPost]
    public async Task<ActionResult<PromotionDto>> Create(PromotionRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await promotions.CreateAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public Task<PromotionDto> Update(Guid id, PromotionRequest request, CancellationToken cancellationToken) =>
        promotions.UpdateAsync(id, request, cancellationToken);

    [HttpPost("{id:guid}/activate")]
    public Task<PromotionDto> Activate(Guid id, CancellationToken cancellationToken) => promotions.SetActiveAsync(id, true, cancellationToken);

    [HttpPost("{id:guid}/deactivate")]
    public Task<PromotionDto> Deactivate(Guid id, CancellationToken cancellationToken) => promotions.SetActiveAsync(id, false, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await promotions.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
