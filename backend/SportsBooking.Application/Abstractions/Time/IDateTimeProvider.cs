namespace SportsBooking.Application.Abstractions.Time;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    TimeZoneInfo LocalTimeZone { get; }
    DateOnly LocalToday { get; }
    DateTime ToUtc(DateOnly date, TimeOnly time);
}
