namespace SportsBooking.Application.Abstractions.Security;

public interface ICurrentUser
{
    Guid? Id { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    Guid RequiredId { get; }
}
