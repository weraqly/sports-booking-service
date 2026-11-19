using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Users;

public sealed record UserDto(
    Guid Id,
    string Email,
    string FullName,
    string? Phone,
    string? PhotoUrl,
    string? Preferences,
    DateOnly? DateOfBirth,
    UserRole Role,
    DateTime CreatedAt);

public static class UserMappings
{
    public static UserDto ToDto(this User user) => new(
        user.Id,
        user.Email,
        user.FullName,
        user.Phone,
        user.PhotoUrl,
        user.Preferences,
        user.DateOfBirth,
        user.Role,
        user.CreatedAt);
}
