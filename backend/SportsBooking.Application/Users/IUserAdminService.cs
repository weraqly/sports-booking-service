namespace SportsBooking.Application.Users;

public interface IUserAdminService
{
    Task<IReadOnlyList<UserDto>> ListAsync(string? search, CancellationToken cancellationToken = default);
    Task<UserDto> ChangeRoleAsync(Guid userId, ChangeRoleRequest request, CancellationToken cancellationToken = default);
}
