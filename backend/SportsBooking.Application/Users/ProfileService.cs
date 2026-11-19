using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Users;

public class ProfileService(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ICurrentUser currentUser) : IProfileService
{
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

    private async Task<User> LoadCurrentAsync(CancellationToken cancellationToken)
    {
        var id = currentUser.RequiredId;
        return await users.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(nameof(User), id);
    }
}
