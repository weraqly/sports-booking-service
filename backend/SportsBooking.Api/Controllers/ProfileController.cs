using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Application.Users;

namespace SportsBooking.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/profile")]
public class ProfileController(IProfileService profileService) : ControllerBase
{
    [HttpGet]
    public Task<UserDto> Get(CancellationToken cancellationToken) =>
        profileService.GetAsync(cancellationToken);

    [HttpPut]
    public Task<UserDto> Update(UpdateProfileRequest request, CancellationToken cancellationToken) =>
        profileService.UpdateAsync(request, cancellationToken);

    [HttpPost("photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<UserDto> UploadPhoto(IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        return await profileService.UploadPhotoAsync(stream, file.Length, cancellationToken);
    }

    [HttpDelete("photo")]
    public Task<UserDto> DeletePhoto(CancellationToken cancellationToken) =>
        profileService.DeletePhotoAsync(cancellationToken);

    [HttpPut("password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        await profileService.ChangePasswordAsync(request, cancellationToken);
        return NoContent();
    }
}
