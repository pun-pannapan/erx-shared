namespace Shared.Application.Interfaces;

public interface ICache
{
    Task SetRecordAsync<T>(string key, T value, TimeSpan? expiry = null);
    Task<T> GetRecordAsync<T>(string key);
    Task<List<T>> GetRecordsAsync<T>(params string[] keys);
    Task<T> GetRecordAsync<T>(string key, TimeSpan? expiry);
    Task RemoveAsync(string key);
    Task<bool> KeyExistsAsync(string key);
}
