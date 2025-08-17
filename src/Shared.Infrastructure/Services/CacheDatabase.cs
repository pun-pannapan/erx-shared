using Shared.Application.Interfaces;
using StackExchange.Redis;

namespace Shared.Infrastructure.Services;

internal class CacheDatabase : ICache
{
    private readonly IDatabase _database;

    public CacheDatabase(IDatabase database)
    {
        _database = database;
    }

    public async Task SetRecordAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        var trans = _database.CreateTransaction();
        var json = System.Text.Json.JsonSerializer.Serialize(value);
        await _database.StringSetAsync(key, json, expiry);
        await trans.ExecuteAsync();
    }

    public async Task<T> GetRecordAsync<T>(string key)
    {
        var json = await _database.StringGetAsync(key);
        return string.IsNullOrWhiteSpace(json) ? default : System.Text.Json.JsonSerializer.Deserialize<T>(json);
    }

    public async Task<List<T>> GetRecordsAsync<T>(params string[] keys)
    {
        var json = await _database.StringGetAsync(keys.Select(e => new RedisKey(e)).ToArray());

        var results = new List<T>();
        foreach (var r in json.Where(e => e.HasValue))
        {
            results.Add(System.Text.Json.JsonSerializer.Deserialize<T>(r));
        }
        return results;
    }

    public async Task<T> GetRecordAsync<T>(string key, TimeSpan? expiry)
    {
        var model = await GetRecordAsync<T>(key);
        if (model is null)
        {
            return default;
        }

        expiry ??= TimeSpan.FromMinutes(60);
        await SetRecordAsync(key, model, expiry);
        return model;
    }

    public async Task RemoveAsync(string key)
    {
        var trans = _database.CreateTransaction();
        await _database.KeyDeleteAsync(key);
        await trans.ExecuteAsync();
    }

    public Task<bool> KeyExistsAsync(string key)
    {
        return _database.KeyExistsAsync(key);
    }
}
