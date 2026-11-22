using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Catalog.Admin;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/trainers")]
public class AdminTrainersController(ITrainerAdminService service, ICatalogQueries queries) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public Task<TrainerDetailsDto> Get(Guid id, CancellationToken cancellationToken) =>
        queries.GetTrainerAsync(id, true, cancellationToken);

    [HttpPost]
    public async Task<ActionResult<TrainerDetailsDto>> Create(TrainerRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await service.CreateAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public Task<TrainerDetailsDto> Update(Guid id, TrainerRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
