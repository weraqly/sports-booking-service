using SportsBooking.Application.Common.Exceptions;

namespace SportsBooking.Application.Users;

public static class PasswordPolicy
{
    public const int MinLength = 8;

    public static void Validate(string password, string field = "password")
    {
        if (password.Length < MinLength || !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            throw new ValidationException(field, $"Password must be at least {MinLength} characters long and contain letters and digits.");
        }
    }
}
