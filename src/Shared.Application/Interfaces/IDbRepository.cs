using Shared.Domain.DataTransferObjects;
using Shared.Domain.Models;
using System.Linq.Expressions;

namespace Shared.Application.Interfaces;

public interface IDbRepository<T> where T : IBaseModel
{
    Task<T> GetEntityByIdAsync(
        string id,
        bool ignoreCache = false,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default);

    Task<T> GetEntityByIdAsync(
        string id,
        string partitionKey,
        bool ignoreCache = false,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default);

    Task CreateEntityAsync(T entity, CancellationToken cancellationToken = default);

    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    Task DeleteAsync(string id, CancellationToken cancellationToken = default);

    Task DeleteAsync(string id, string partitionKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);

    Task<IQueryable<T>> Queryable(CancellationToken cancellationToken = default);

    Task<IQueryable<TResult>> Queryable<TResult>(
        Expression<Func<T, TResult>> selector,
        bool allowSynchronousQueryExecution = false,
        CancellationToken cancellationToken = default);

    IAsyncEnumerable<List<TResult>> QueryAsyncEnumerable<TResult>(
        IQueryable<TResult> query,
        CancellationToken cancellationToken = default);

    IAsyncEnumerable<List<TResult>> QueryAsyncEnumerable<TResult>(
        Expression<Func<T, TResult>> selector,
        Expression<Func<T, bool>> predicate = default,
        CancellationToken cancellationToken = default);

    IAsyncEnumerable<List<T>> QueryAsyncEnumerable(
        Expression<Func<T, bool>> predicate = default,
        CancellationToken cancellationToken = default);

    Task<List<TResult>> QueryAsync<TResult>(
        Expression<Func<T, TResult>> selector,
        Expression<Func<T, bool>> predicate = default,
        string cacheKey = default,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default);

    Task<List<TResult>> QueryAsync<TResult>(
        IQueryable<TResult> query,
        string cacheKey = default,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default);

    Task<List<T>> QueryAsync(
        IQueryable<T> query,
        string cacheKey = default,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default);

    Task<List<TResult>> QueryAsync<TResult>(
        IQueryable<TResult> query,
        IDictionary<string, string> filters,
        Expression<Func<TResult, bool>> customExpression = default,
        CancellationToken cancellationToken = default
    );

    Task<PaginationResponse<TResult>> QueryAsync<TResult, TKey>(
        IQueryable<TResult> query,
        int page,
        int pageSize,
        Expression<Func<TResult, TKey>> orderExpression = default,
        IDictionary<string, string> filters = default,
        Expression<Func<TResult, bool>> customExpression = default,
        CancellationToken cancellationToken = default
    );

    Task<int> CountAsync<TResult>(IQueryable<TResult> query, CancellationToken cancellationToken = default);
}
