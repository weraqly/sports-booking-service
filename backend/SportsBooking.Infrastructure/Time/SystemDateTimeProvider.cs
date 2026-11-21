using SportsBooking.Application.Abstractions.Time;

namespace SportsBooking.Infrastructure.Time;

public class SystemDateTimeProvider(TimeZoneInfo localTimeZone) : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;

    public TimeZoneInfo LocalTimeZone { get; } = localTimeZone;

    public DateOnly LocalToday => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(UtcNow, LocalTimeZone));

    public DateTime ToUtc(DateOnly date, TimeOnly time) => TimeZoneResolver.ToUtc(date, time, LocalTimeZone);
}
