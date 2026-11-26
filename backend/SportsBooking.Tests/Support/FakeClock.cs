using SportsBooking.Application.Abstractions.Time;
using SportsBooking.Infrastructure.Time;

namespace SportsBooking.Tests.Support;

public sealed class FakeClock(DateTime utcNow) : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = utcNow;

    public TimeZoneInfo LocalTimeZone { get; } = TimeZoneResolver.Resolve(null);

    public DateOnly LocalToday => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(UtcNow, LocalTimeZone));

    public DateTime ToUtc(DateOnly date, TimeOnly time) => TimeZoneResolver.ToUtc(date, time, LocalTimeZone);
}
