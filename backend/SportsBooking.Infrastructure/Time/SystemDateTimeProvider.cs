using SportsBooking.Application.Abstractions.Time;

namespace SportsBooking.Infrastructure.Time;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
