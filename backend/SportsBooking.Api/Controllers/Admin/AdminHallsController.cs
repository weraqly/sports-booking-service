using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Catalog.Admin;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/halls")]
public class AdminHallsController(IHallAdminService service, ICatalogQueries queries) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<HallDto>> List([FromQuery] HallFilter filter, CancellationToken cancellationToken) =>
        queries.ListHallsAsync(filter with { IncludeInactive = true }, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<HallDto> Get(Guid id, CancellationToken cancellationToken) =>
        queries.GetHallAsync(id, true, cancellationToken);

    [HttpPost]
    public async Task<ActionResult<HallDto>> Create(CreateHallRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await service.CreateAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public Task<HallDto> Update(Guid id, UpdateHallRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
