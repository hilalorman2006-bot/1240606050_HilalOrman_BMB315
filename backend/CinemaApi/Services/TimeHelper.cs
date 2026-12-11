namespace CinemaApi.Services;

// Sinema yerel saati (Türkiye) ile çalışır
public static class TimeHelper
{
    private static readonly TimeZoneInfo Tz = FindZone();

    private static TimeZoneInfo FindZone()
    {
        foreach (var id in new[] { "Europe/Istanbul", "Turkey Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); } catch (TimeZoneNotFoundException) { }
        }
        return TimeZoneInfo.Local;
    }

    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Tz);
    public static DateOnly Today => DateOnly.FromDateTime(Now);
    public static bool HasStarted(DateOnly date, TimeOnly time) => date.ToDateTime(time) <= Now;
}
