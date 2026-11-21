namespace SportsBooking.Infrastructure.Time;

public static class TimeZoneResolver
{
    public const string DefaultTimeZoneId = "Europe/Kyiv";

    private static readonly string[] Fallbacks = ["Europe/Kyiv", "Europe/Kiev", "FLE Standard Time"];

    public static TimeZoneInfo Resolve(string? timeZoneId)
    {
        var candidates = string.IsNullOrWhiteSpace(timeZoneId) ? Fallbacks : [timeZoneId, .. Fallbacks];

        foreach (var id in candidates)
        {
            if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var timeZone))
            {
                return timeZone;
            }
        }

        return TimeZoneInfo.Utc;
    }

    public static DateTime ToUtc(DateOnly date, TimeOnly time, TimeZoneInfo timeZone)
    {
        var local = DateTime.SpecifyKind(date.ToDateTime(time), DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(local, timeZone);
    }
}
