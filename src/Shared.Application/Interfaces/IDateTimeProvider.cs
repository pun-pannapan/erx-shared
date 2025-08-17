namespace Shared.Application.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    DateTime ThaiTime { get; }
    DateTime ConvertTimestampToUtcDateTime(long ticks);
    DateTime ConvertTimestampToThaiDateTime(long ticks);
    DateTime ConvertEpochTimestampToUtcDateTime(long ticks);
    DateTime ConvertEpochTimestampToThaiDateTime(long ticks);
    DateTime Parse(string datetime);
    DateTime Parse(string datetime, string format);
    bool TryParse(string datetime, out DateTime d);
    long ConvertToEpochTimestamp(DateTime datetime);
}
