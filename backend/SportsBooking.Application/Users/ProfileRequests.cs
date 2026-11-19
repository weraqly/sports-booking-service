using System.ComponentModel.DataAnnotations;

namespace SportsBooking.Application.Users;

public sealed record UpdateProfileRequest(
    [Required, StringLength(200, MinimumLength = 2)] string FullName,
    [Phone, StringLength(30)] string? Phone,
    DateOnly? DateOfBirth,
    [StringLength(1000)] string? Preferences);

public sealed record ChangePasswordRequest(
    [Required] string CurrentPassword,
    [Required, StringLength(100, MinimumLength = 8)] string NewPassword);

public sealed record ChangeRoleRequest([Required] string Role);
