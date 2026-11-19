using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Api.Security;
using SportsBooking.Application.Users;

namespace SportsBooking.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/users")]
public class AdminUsersController(IUserAdminService userAdminService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<UserDto>> List([FromQuery] string? search, CancellationToken cancellationToken) =>
        userAdminService.ListAsync(search, cancellationToken);

    [HttpPut("{id:guid}/role")]
    public Task<UserDto> ChangeRole(Guid id, ChangeRoleRequest request, CancellationToken cancellationToken) =>
        userAdminService.ChangeRoleAsync(id, request, cancellationToken);
}
