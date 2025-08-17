namespace Shared.Infrastructure.Options;

public class RedisCacheOptions
{
    public string ConnectionString { get; set; }
    public TimeSpan? DefaultTimeSpan { get; set; }
}
