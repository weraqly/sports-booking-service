using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Users;

public class UserAdminService(IUserRepository users, IUnitOfWork unitOfWork, ICurrentUser currentUser) : IUserAdminService
{
    public async Task<IReadOnlyList<UserDto>> ListAsync(string? search, CancellationToken cancellationToken = default)
    {
        var term = search?.Trim();
        var all = await users.ListAsync(cancellationToken);

        return all
            .Where(u => string.IsNullOrEmpty(term)
                || u.Email.Contains(term, StringComparison.OrdinalIgnoreCase)
                || u.FullName.Contains(term, StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(u => u.FullName)
            .Select(u => u.ToDto())
            .ToList();
    }

    public async Task<UserDto> ChangeRoleAsync(Guid userId, ChangeRoleRequest request, CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
        {
            throw new ValidationException(nameof(request.Role), "Unknown role.");
        }

        if (userId == currentUser.RequiredId && role != UserRole.Admin)
        {
            throw new ConflictException("You cannot remove the administrator role from yourself.");
        }

        var user = await users.GetByIdAsync(userId, cancellationToken) ?? throw new NotFoundException(nameof(User), userId);
        user.ChangeRole(role);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user.ToDto();
    }
}
