using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Catalog.Admin;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/centers")]
public class AdminCentersController(ISportCenterAdminService service, ICatalogQueries queries) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public Task<SportCenterDetailsDto> Get(Guid id, CancellationToken cancellationToken) =>
        queries.GetCenterAsync(id, true, cancellationToken);

    [HttpPost]
    public async Task<ActionResult<SportCenterDetailsDto>> Create(SportCenterRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await service.CreateAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public Task<SportCenterDetailsDto> Update(Guid id, SportCenterRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
