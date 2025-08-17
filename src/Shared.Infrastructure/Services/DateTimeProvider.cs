using Shared.Application.Interfaces;
using System.Globalization;

namespace Shared.Infrastructure.Services;

internal class DateTimeProvider : IDateTimeProvider
{
    private static readonly string[] SupportedDateTimeFormat =
    {
        "yyyy-MM-ddTHH:mm:ss",
        "yyyy-MM-ddTHH:mm:ssZ",
        "yyyy-MM-dd",
        "d MMM. yyyy",
        "yyyyMMddHHmmss"
    };
    public DateTime UtcNow => DateTime.UtcNow;
    public DateTime ThaiTime => UtcNow.AddHours(7);
    public DateTime ConvertTimestampToUtcDateTime(long ticks) => new(ticks, DateTimeKind.Utc);
    public DateTime ConvertTimestampToThaiDateTime(long ticks) => new DateTime(ticks).AddHours(7);
    public DateTime ConvertEpochTimestampToUtcDateTime(long ticks) => new DateTime(1970, 1, 1).AddSeconds(ticks);
    public DateTime ConvertEpochTimestampToThaiDateTime(long ticks) => new DateTime(1970, 1, 1).AddSeconds(ticks).AddHours(7);

    public DateTime Parse(string datetime)
    {
        if (string.IsNullOrWhiteSpace(datetime)) return default;
        var result =
            (DateTime.TryParseExact(datetime, SupportedDateTimeFormat, null, DateTimeStyles.AssumeUniversal, out var dt)
                ? dt
                : default).ToUniversalTime();

        return result;
    }

    public DateTime Parse(string datetime, string format)
    {
        if (string.IsNullOrWhiteSpace(datetime)) return default;
        var result =
            (DateTime.TryParseExact(datetime, format, null, DateTimeStyles.AssumeUniversal, out var dt)
                ? dt
                : default).ToUniversalTime();

        return result;
    }

    public bool TryParse(string datetime, out DateTime d)
    {
        if (string.IsNullOrWhiteSpace(datetime))
        {
            d = DateTime.MinValue;
            return false;
        }
        var result = DateTime.TryParseExact(datetime, SupportedDateTimeFormat, null, DateTimeStyles.AssumeUniversal, out var dt);
        d = dt.ToUniversalTime();
        return result;
    }

    public long ConvertToEpochTimestamp(DateTime datetime)
    {
        var t = datetime - new DateTime(1970, 1, 1);
        return (long)t.TotalSeconds;
    }
}
