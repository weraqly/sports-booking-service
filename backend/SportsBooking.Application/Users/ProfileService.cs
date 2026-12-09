using SportsBooking.Application.Abstractions.Files;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Users;

public class ProfileService(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IFileStorage fileStorage,
    ICurrentUser currentUser) : IProfileService
{
    private const string PhotoFolder = "avatars";

    public async Task<UserDto> GetAsync(CancellationToken cancellationToken = default) =>
        (await LoadCurrentAsync(cancellationToken)).ToDto();

    public async Task<UserDto> UpdateAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var user = await LoadCurrentAsync(cancellationToken);
        user.UpdateProfile(request.FullName, request.Phone, request.DateOfBirth, request.Preferences);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user.ToDto();
    }

    public async Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await LoadCurrentAsync(cancellationToken);

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new ValidationException(nameof(request.CurrentPassword), "Current password is incorrect.");
        }

        PasswordPolicy.Validate(request.NewPassword, nameof(request.NewPassword));
        user.ChangePassword(passwordHasher.Hash(request.NewPassword));
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserDto> UploadPhotoAsync(Stream content, long length, CancellationToken cancellationToken = default)
    {
        if (length > ProfilePhotoPolicy.MaxBytes)
        {
            throw new ValidationException(ProfilePhotoPolicy.Field, "The photo must not exceed 2 MB.");
        }

        var user = await LoadCurrentAsync(cancellationToken);
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        var extension = ProfilePhotoPolicy.DetectExtension(buffer.GetBuffer().AsSpan(0, (int)Math.Min(buffer.Length, 16)), buffer.Length);

        buffer.Position = 0;
        var url = await fileStorage.SaveAsync(buffer, PhotoFolder, extension, cancellationToken);
        var previous = user.PhotoUrl;
        user.ChangePhoto(url);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (previous is not null)
        {
            await fileStorage.DeleteAsync(previous, cancellationToken);
        }

        return user.ToDto();
    }

    public async Task<UserDto> DeletePhotoAsync(CancellationToken cancellationToken = default)
    {
        var user = await LoadCurrentAsync(cancellationToken);
        var previous = user.PhotoUrl;
        user.ChangePhoto(null);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (previous is not null)
        {
            await fileStorage.DeleteAsync(previous, cancellationToken);
        }

        return user.ToDto();
    }

    private async Task<User> LoadCurrentAsync(CancellationToken cancellationToken)
    {
        var id = currentUser.RequiredId;
        return await users.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(nameof(User), id);
    }
}
