using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Catalog.Admin;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/sections")]
public class AdminSectionsController(ISectionAdminService service, ICatalogQueries queries) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<SectionDto>> List([FromQuery] SectionFilter filter, CancellationToken cancellationToken) =>
        queries.ListSectionsAsync(filter with { IncludeInactive = true }, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<SectionDetailsDto> Get(Guid id, CancellationToken cancellationToken) =>
        queries.GetSectionAsync(id, true, cancellationToken);

    [HttpPost]
    public async Task<ActionResult<SectionDetailsDto>> Create(SectionRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await service.CreateAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public Task<SectionDetailsDto> Update(Guid id, SectionRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
