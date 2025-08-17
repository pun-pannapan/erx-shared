using Microsoft.Extensions.Options;
using Shared.Application.Interfaces;
using Shared.Domain.DataTransferObjects;
using Shared.Domain.Models;
using Shared.Infrastructure.Options;
using System.Linq.Expressions;

namespace Shared.Infrastructure.Services;

internal class CosmosDbCacheService<T> : IDbRepository<T> where T : IBaseModel
{
    private readonly ICache _cache;
    private readonly IDbRepository<T> _repository;
    private readonly IOptions<RedisCacheOptions> _options;
    private readonly string _keyPrefix = $"{typeof(T).Name}";

    public CosmosDbCacheService(ICache cache, IDbRepository<T> repository, IOptions<RedisCacheOptions> options)
    {
        _cache = cache;
        _repository = repository;
        _options = options;
    }

    public async Task<T> GetEntityByIdAsync(string id, bool ignoreCache = false, TimeSpan? expiry = default, CancellationToken cancellationToken = default)
    {
        var key = $"{_keyPrefix}.{id}";
        if (!ignoreCache && await _cache.KeyExistsAsync(key))
        {
            return await _cache.GetRecordAsync<T>(key);
        }

        var result = await _repository.GetEntityByIdAsync(id, ignoreCache, expiry, cancellationToken);
        if (result is not null)
            await _cache.SetRecordAsync(key, result, expiry ?? _options.Value.DefaultTimeSpan ?? TimeSpan.FromMinutes(10));
        return result;
    }

    public async Task<T> GetEntityByIdAsync(string id, string partitionKey, bool ignoreCache = false, TimeSpan? expiry = default, CancellationToken cancellationToken = default)
    {
        var key = $"{_keyPrefix}.{id}";
        if (!ignoreCache && await _cache.KeyExistsAsync(key))
        {
            return await _cache.GetRecordAsync<T>(key);
        }

        var result = await _repository.GetEntityByIdAsync(id, partitionKey, ignoreCache, expiry, cancellationToken);
        if (result is not null)
            await _cache.SetRecordAsync(key, result, expiry ?? _options.Value.DefaultTimeSpan ?? TimeSpan.FromMinutes(10));
        return result;
    }

    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _repository.UpdateAsync(entity, cancellationToken);
        var key = $"{_keyPrefix}.{entity.Id}";
        if (await _cache.KeyExistsAsync(key))
        {
            await _cache.RemoveAsync(key);
        }
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        await _repository.DeleteAsync(id, cancellationToken);
        var key = $"{_keyPrefix}.{id}";
        if (await _cache.KeyExistsAsync(key))
        {
            await _cache.RemoveAsync(key);
        }
    }

    public async Task DeleteAsync(string id, string partitionKey, CancellationToken cancellationToken = default)
    {
        await _repository.DeleteAsync(id, partitionKey, cancellationToken);
        var key = $"{_keyPrefix}.{id}";
        if (await _cache.KeyExistsAsync(key))
        {
            await _cache.RemoveAsync(key);
        }
    }

    public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _repository.DeleteAsync(entity, cancellationToken);
        var key = $"{_keyPrefix}.{entity.Id}";
        if (await _cache.KeyExistsAsync(key))
        {
            await _cache.RemoveAsync(key);
        }
    }

    public Task CreateEntityAsync(T entity, CancellationToken cancellationToken = default) =>
        _repository.CreateEntityAsync(entity, cancellationToken);

    public Task<IQueryable<T>> Queryable(CancellationToken cancellationToken = default) =>
        _repository.Queryable(cancellationToken);

    public Task<IQueryable<TResult>> Queryable<TResult>(
        Expression<Func<T, TResult>> selector,
        bool allowSynchronousQueryExecution = false,
        CancellationToken cancellationToken = default) =>
        _repository.Queryable(selector, allowSynchronousQueryExecution, cancellationToken);

    public IAsyncEnumerable<List<TResult>> QueryAsyncEnumerable<TResult>(
        IQueryable<TResult> query,
        CancellationToken cancellationToken = default) =>
        _repository.QueryAsyncEnumerable(query, cancellationToken);

    public IAsyncEnumerable<List<TResult>> QueryAsyncEnumerable<TResult>(
        Expression<Func<T, TResult>> selector,
        Expression<Func<T, bool>> predicate = default,
        CancellationToken cancellationToken = default) =>
        _repository.QueryAsyncEnumerable(selector, predicate, cancellationToken);

    public IAsyncEnumerable<List<T>> QueryAsyncEnumerable(
        Expression<Func<T, bool>> predicate = default,
        CancellationToken cancellationToken = default) =>
        _repository.QueryAsyncEnumerable(predicate, cancellationToken);

    public Task<List<TResult>> QueryAsync<TResult>(
        IQueryable<TResult> query,
        IDictionary<string, string> filters,
        Expression<Func<TResult, bool>> customExpression = default,
        CancellationToken cancellationToken = default
    ) => _repository.QueryAsync(query, filters, customExpression, cancellationToken);

    public Task<PaginationResponse<TResult>> QueryAsync<TResult, TKey>(
        IQueryable<TResult> query,
        int page,
        int pageSize,
        Expression<Func<TResult, TKey>> orderExpression = default,
        IDictionary<string, string> filters = default,
        Expression<Func<TResult, bool>> customExpression = default,
        CancellationToken cancellationToken = default) =>
        _repository.QueryAsync(query, page, pageSize, orderExpression, filters, customExpression, cancellationToken);

    public Task<int> CountAsync<TResult>(IQueryable<TResult> query, CancellationToken cancellationToken = default) =>
        _repository.CountAsync(query, cancellationToken);

    public async Task<List<TResult>> QueryAsync<TResult>(
        Expression<Func<T, TResult>> selector,
        Expression<Func<T, bool>> predicate = default,
        string cacheKey = default,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(cacheKey) && await _cache.KeyExistsAsync(cacheKey))
        {
            return await _cache.GetRecordAsync<List<TResult>>(cacheKey);
        }

        var result = await _repository.QueryAsync(selector, predicate, cacheKey, expiry, cancellationToken);
        if (!string.IsNullOrWhiteSpace(cacheKey) && result.Any())
        {
            await _cache.SetRecordAsync(cacheKey, result, expiry ?? _options.Value.DefaultTimeSpan ?? TimeSpan.FromMinutes(10));
        }

        return result;
    }

    public async Task<List<TResult>> QueryAsync<TResult>(
        IQueryable<TResult> query,
        string cacheKey = default,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(cacheKey) && await _cache.KeyExistsAsync(cacheKey))
        {
            return await _cache.GetRecordAsync<List<TResult>>(cacheKey);
        }

        var result = await _repository.QueryAsync(query, cacheKey, expiry, cancellationToken);
        if (!string.IsNullOrWhiteSpace(cacheKey) && result.Any())
        {
            await _cache.SetRecordAsync(cacheKey, result, expiry ?? _options.Value.DefaultTimeSpan ?? TimeSpan.FromMinutes(10));
        }

        return result;
    }

    public async Task<List<T>> QueryAsync(
        IQueryable<T> query,
        string cacheKey = default,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(cacheKey) && await _cache.KeyExistsAsync(cacheKey))
        {
            return await _cache.GetRecordAsync<List<T>>(cacheKey);
        }

        var result = await _repository.QueryAsync(query, cacheKey, expiry, cancellationToken);
        if (!string.IsNullOrWhiteSpace(cacheKey) && result.Any())
        {
            await _cache.SetRecordAsync(cacheKey, result, expiry ?? _options.Value.DefaultTimeSpan ?? TimeSpan.FromMinutes(10));
        }

        return result;
    }
}
