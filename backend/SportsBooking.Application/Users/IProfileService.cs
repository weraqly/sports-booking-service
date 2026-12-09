namespace SportsBooking.Application.Users;

public interface IProfileService
{
    Task<UserDto> GetAsync(CancellationToken cancellationToken = default);
    Task<UserDto> UpdateAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken = default);
    Task<UserDto> UploadPhotoAsync(Stream content, long length, CancellationToken cancellationToken = default);
    Task<UserDto> DeletePhotoAsync(CancellationToken cancellationToken = default);
}
