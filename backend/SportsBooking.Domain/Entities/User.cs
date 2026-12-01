using SportsBooking.Domain.Common;
using SportsBooking.Domain.Enums;
using SportsBooking.Domain.Events;

namespace SportsBooking.Domain.Entities;

public class User : AggregateRoot
{
    private User()
    {
    }

    public User(string email, string passwordHash, string fullName, UserRole role = UserRole.User)
    {
        Email = Guard.NotEmpty(email, nameof(Email)).ToLowerInvariant();
        PasswordHash = Guard.NotEmpty(passwordHash, nameof(PasswordHash));
        FullName = Guard.NotEmpty(fullName, nameof(FullName));
        Role = role;
        CreatedAt = DateTime.UtcNow;
        AddDomainEvent(new UserRegisteredEvent(Id, Email));
    }

    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? PhotoUrl { get; private set; }
    public string? Preferences { get; private set; }
    public DateOnly? DateOfBirth { get; private set; }
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public LoyaltyCard? LoyaltyCard { get; private set; }
    public ICollection<Booking> Bookings { get; private set; } = [];
    public ICollection<Membership> Memberships { get; private set; } = [];
    public ICollection<Notification> Notifications { get; private set; } = [];

    public bool IsAdmin => Role == UserRole.Admin;

    public void UpdateProfile(string fullName, string? phone, DateOnly? dateOfBirth, string? preferences)
    {
        FullName = Guard.NotEmpty(fullName, nameof(FullName));
        Phone = phone?.Trim();
        DateOfBirth = dateOfBirth;
        Preferences = preferences?.Trim();
    }

    public void ChangePhoto(string? photoUrl) => PhotoUrl = photoUrl;

    public void ChangePassword(string passwordHash) =>
        PasswordHash = Guard.NotEmpty(passwordHash, nameof(PasswordHash));

    public void ChangeRole(UserRole role) => Role = role;

    public int? AgeAt(DateOnly date)
    {
        if (DateOfBirth is not { } birth)
        {
            return null;
        }

        var age = date.Year - birth.Year;
        return birth > date.AddYears(-age) ? age - 1 : age;
    }
}
