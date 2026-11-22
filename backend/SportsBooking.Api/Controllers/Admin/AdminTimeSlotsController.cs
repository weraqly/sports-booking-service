using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Catalog;
using SportsBooking.Application.Catalog.Admin;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/slots")]
public class AdminTimeSlotsController(ITimeSlotAdminService service, ICatalogQueries queries) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<TimeSlotDto>> List([FromQuery] TimeSlotFilter filter, CancellationToken cancellationToken) =>
        queries.ListTimeSlotsAsync(filter with { IncludeInactive = true }, cancellationToken);

    [HttpPost]
    public async Task<ActionResult<TimeSlotDto>> Create(CreateTimeSlotRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await service.CreateAsync(request, cancellationToken));

    [HttpPost("generate")]
    public Task<GeneratedSlotsDto> Generate(GenerateTimeSlotsRequest request, CancellationToken cancellationToken) =>
        service.GenerateAsync(request, cancellationToken);

    [HttpPut("{id:guid}")]
    public Task<TimeSlotDto> Reschedule(Guid id, RescheduleTimeSlotRequest request, CancellationToken cancellationToken) =>
        service.RescheduleAsync(id, request, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
