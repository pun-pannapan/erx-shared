using FluentValidation;
using FluentValidation.Results;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using Serilog;
using Shared.Application.Interfaces;
using Shared.Domain.Attributes;
using Shared.Domain.DataTransferObjects;
using Shared.Domain.Models;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using Enum = System.Enum;

namespace Shared.Infrastructure.Services;

internal class CosmosDbService<T> : IDbRepository<T> where T : IBaseModel
{
    private readonly Database _database;
    private readonly string _containerName;
    private readonly string _partitionKey;
    private readonly IEnumerable<IValidator<T>> _validators;
    private Container _container;
    private readonly ILogger _logger;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CosmosDbService(CosmosClient client, IEnumerable<IValidator<T>> validators, ILogger logger, IDateTimeProvider dateTimeProvider)
    {
        _validators = validators;
        _logger = logger;
        _dateTimeProvider = dateTimeProvider;
        var type = typeof(T);
        var databaseName = GetDatabaseName(type);
        _database = client.GetDatabase(databaseName);
        _containerName = GetContainerName(type);
        _partitionKey = GetPartitionKey(type);
    }

    public async Task<T> GetEntityByIdAsync(
        string id,
        bool ignoreCache = false,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default)
    {
        return string.IsNullOrWhiteSpace(id)
            ? default
            : await GetEntityByIdAsync(id, id, ignoreCache, expiry, cancellationToken);
    }

    public async Task<T> GetEntityByIdAsync(
        string id,
        string partitionKey,
        bool ignoreCache = false,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var container = await GetOrCreateContainerAsync(cancellationToken);
            var item = await container.ReadItemAsync<T>(id, new PartitionKey(partitionKey), cancellationToken: cancellationToken);
            _logger
                .ForContext("Query by ID", id)
                .ForContext("Charge", item.RequestCharge)
                .Debug("Cosmos query by ID");
            return item.Resource;
        }
        catch (CosmosException e)
        {
            return e.StatusCode switch
            {
                HttpStatusCode.NotFound => default,
                _ => throw e
            };
        }
    }

    public async Task CreateEntityAsync(T entity, CancellationToken cancellationToken = default)
    {
        await ValidateEntityAsync(entity, cancellationToken);

        var container = await GetOrCreateContainerAsync(cancellationToken);
        await container.CreateItemAsync(entity, GetPartitionKeyValue(entity), cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await ValidateEntityAsync(entity, cancellationToken);

        var container = await GetOrCreateContainerAsync(cancellationToken);
        await container.UpsertItemAsync(entity, GetPartitionKeyValue(entity), cancellationToken: cancellationToken);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var container = await GetOrCreateContainerAsync(cancellationToken);
        await container.DeleteItemAsync<T>(id, new PartitionKey(id), cancellationToken: cancellationToken);
    }

    public async Task DeleteAsync(string id, string partitionKey, CancellationToken cancellationToken = default)
    {
        var container = await GetOrCreateContainerAsync(cancellationToken);
        await container.DeleteItemAsync<T>(id, new PartitionKey(partitionKey), cancellationToken: cancellationToken);
    }

    public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        var container = await GetOrCreateContainerAsync(cancellationToken);
        await container.DeleteItemAsync<T>(entity.Id, GetPartitionKeyValue(entity), cancellationToken: cancellationToken);
    }

    public async Task<IQueryable<T>> Queryable(CancellationToken cancellationToken = default)
    {
        var container = await GetOrCreateContainerAsync(cancellationToken);
        return container.GetItemLinqQueryable<T>();
    }

    public async Task<IQueryable<TResult>> Queryable<TResult>(
        Expression<Func<T, TResult>> selector,
        bool allowSynchronousQueryExecution = false,
        CancellationToken cancellationToken = default)
    {
        var container = await GetOrCreateContainerAsync(cancellationToken);
        return container.GetItemLinqQueryable<T>(allowSynchronousQueryExecution: allowSynchronousQueryExecution).Select(selector);
    }

    public async IAsyncEnumerable<List<TResult>> QueryAsyncEnumerable<TResult>(
        IQueryable<TResult> query,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var container = await GetOrCreateContainerAsync(cancellationToken);
        var definition = query.ToQueryDefinition();
        using var iterator = container.GetItemQueryIterator<TResult>(definition);
        while (iterator.HasMoreResults)
        {
            var result = new List<TResult>();
            var response = await iterator.ReadNextAsync(cancellationToken);
            result.AddRange(response);
            _logger
                .ForContext("Query", definition.QueryText)
                .Debug("Cosmos query charge {Charge}", response.RequestCharge);
            yield return result;
        }
    }

    public async IAsyncEnumerable<List<TResult>> QueryAsyncEnumerable<TResult>(
        Expression<Func<T, TResult>> selector,
        Expression<Func<T, bool>> predicate = default,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var container = await GetOrCreateContainerAsync(cancellationToken);
        predicate ??= m => true;
        var query = container.GetItemLinqQueryable<T>()
            .Where(predicate)
            .Select(selector);

        await foreach (var items in QueryAsyncEnumerable(query, cancellationToken))
        {
            var result = new List<TResult>();
            result.AddRange(items);
            yield return result;
        }
    }

    public async IAsyncEnumerable<List<T>> QueryAsyncEnumerable(
        Expression<Func<T, bool>> predicate = default,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await foreach (var items in QueryAsyncEnumerable(m => m, predicate, cancellationToken))
        {
            yield return items;
        }
    }

    public async Task<List<TResult>> QueryAsync<TResult>(
        Expression<Func<T, TResult>> selector,
        Expression<Func<T, bool>> predicate = default,
        string cacheKey = default,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default)
    {
        var result = new List<TResult>();
        await foreach (var items in QueryAsyncEnumerable(selector, predicate, cancellationToken))
        {
            result.AddRange(items);
        }

        return result;
    }

    public async Task<List<TResult>> QueryAsync<TResult>(
        IQueryable<TResult> query,
        string cacheKey = default,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default)
    {
        var result = new List<TResult>();
        await foreach (var items in QueryAsyncEnumerable(query, cancellationToken))
        {
            result.AddRange(items);
        }

        return result;
    }

    public async Task<List<T>> QueryAsync(
        IQueryable<T> query,
        string cacheKey = default,
        TimeSpan? expiry = default,
        CancellationToken cancellationToken = default)
    {
        var result = new List<T>();
        await foreach (var items in QueryAsyncEnumerable(query, cancellationToken))
        {
            result.AddRange(items);
        }

        return result;
    }
    public async Task<List<TResult>> QueryAsync<TResult>(
        IQueryable<TResult> query,
        IDictionary<string, string> filters,
        Expression<Func<TResult, bool>> customExpression = default,
        CancellationToken cancellationToken = default
    )
    {
        var expressions = CreateFilters<TResult>(filters);
        foreach (var expression in expressions)
        {
            query = query.Where(expression);
        }

        if (customExpression is not null)
        {
            query = query.Where(customExpression);
        }

        var result = await QueryAsync(query, cancellationToken: cancellationToken);
        return result;
    }

    public async Task<PaginationResponse<TResult>> QueryAsync<TResult, TKey>(
        IQueryable<TResult> query,
        int page,
        int pageSize,
        Expression<Func<TResult, TKey>> orderExpression = default,
        IDictionary<string, string> filters = default,
        Expression<Func<TResult, bool>> customExpression = default,
        CancellationToken cancellationToken = default
    )
    {
        var expressions = CreateFilters<TResult>(filters);
        foreach (var expression in expressions)
        {
            query = query.Where(expression);
        }

        if (customExpression is not null)
        {
            query = query.Where(customExpression);
        }

        if (orderExpression is not null)
        {
            query = query.OrderByDescending(orderExpression);
        }

        var totalCount = await CountAsync(query, cancellationToken);
        query = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var result = await QueryAsync(query, cancellationToken: cancellationToken);
        var totalPages = Convert.ToInt32(Math.Ceiling(totalCount / (double)pageSize));
        return new PaginationResponse<TResult>
        {
            TotalCount = totalCount,
            PageSize = pageSize,
            CurrentPage = page,
            TotalPages = totalPages,
            Data = result
        };
    }

    public async Task<int> CountAsync<TResult>(IQueryable<TResult> query, CancellationToken cancellationToken = default)
    {
        var container = await GetOrCreateContainerAsync(cancellationToken);
        var q = query.ToQueryDefinition().QueryText;
        var i = q.IndexOf("WHERE", StringComparison.InvariantCultureIgnoreCase);
        var queryText = i == -1
            ? "SELECT VALUE COUNT(root.id) FROM root"
            : $"SELECT VALUE COUNT(root.id) FROM root {q[i..]}";

        using var iterator = container.GetItemQueryIterator<int>(queryText);
        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync(cancellationToken);
            _logger
                .ForContext("Query", queryText)
                .Debug("Cosmos count query charge {Charge}", response.RequestCharge);
            return response.FirstOrDefault();
        }

        return default;
    }

    private List<Expression<Func<TResult, bool>>> CreateFilters<TResult>(IDictionary<string, string> filters)
    {
        var result = new List<Expression<Func<TResult, bool>>>();
        if (filters is null || !filters.Any()) return result;

        var props = typeof(TResult).GetProperties();
        foreach (var prop in props)
        {
            if (!filters.TryGetValue(prop.Name.ToLowerInvariant(), out var value)) continue;

            Expression<Func<TResult, bool>> expression = default;
            var parameter = Expression.Parameter(typeof(TResult), "t");
            var property = Expression.Property(parameter, prop.Name);
            if (prop.PropertyType == typeof(string))
            {
                var method = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                var valueCondition = Expression.Constant(value, prop.PropertyType);
                var methodExpression = Expression.Call(property, method!, valueCondition);
                expression = Expression.Lambda<Func<TResult, bool>>(methodExpression, parameter);
            }
            else if (prop.PropertyType == typeof(int) && int.TryParse(value, out var i))
            {
                var valueCondition = Expression.Constant(i, prop.PropertyType);
                var methodExpression = Expression.Equal(property, valueCondition);
                expression = Expression.Lambda<Func<TResult, bool>>(methodExpression, parameter);
            }
            else if (prop.PropertyType == typeof(long) && long.TryParse(value, out var l))
            {
                var valueCondition = Expression.Constant(l, prop.PropertyType);
                var methodExpression = Expression.Equal(property, valueCondition);
                expression = Expression.Lambda<Func<TResult, bool>>(methodExpression, parameter);
            }
            else if (prop.PropertyType == typeof(DateTime) && _dateTimeProvider.TryParse(value, out var d))
            {
                var valueCondition = Expression.Constant(d, prop.PropertyType);
                var methodExpression = Expression.GreaterThanOrEqual(property, valueCondition);
                expression = Expression.Lambda<Func<TResult, bool>>(methodExpression, parameter);
            }
            else if (prop.PropertyType == typeof(Enum) && Enum.TryParse(prop.PropertyType, value, true, out var v))
            {
                var valueCondition = Expression.Constant(v, prop.PropertyType);
                var methodExpression = Expression.Equal(property, valueCondition);
                expression = Expression.Lambda<Func<TResult, bool>>(methodExpression, parameter);
            }

            if (expression is not null) result.Add(expression);
        }

        return result;
    }

    private async Task ValidateEntityAsync(T entity, CancellationToken cancellation = default)
    {
        if (!_validators.Any()) return;

        var failures = new List<ValidationFailure>();
        foreach (var validator in _validators)
        {
            var results = await validator.ValidateAsync(entity, cancellation);
            if (!results.Errors.Any()) continue;

            failures.AddRange(results.Errors);
        }

        if (failures.Any())
        {
            throw new ValidationException(failures);
        }
    }

    private async Task<Container> GetOrCreateContainerAsync(CancellationToken cancellationToken = default)
    {
        if (_container is not null) return _container;

        var containerResponse = await _database.CreateContainerIfNotExistsAsync(_containerName, _partitionKey, cancellationToken: cancellationToken);
        _container = containerResponse.Container;
        return _container;
    }

    private static string GetDatabaseName(MemberInfo type)
    {
        var databaseNameAttribute = (DatabaseNameAttribute)type.GetCustomAttribute(typeof(DatabaseNameAttribute));
        var databaseName = databaseNameAttribute is null
            ? throw new ArgumentException("Database not specified")
            : databaseNameAttribute.Name.ToLowerInvariant();
        return databaseName;
    }

    private static string GetContainerName(MemberInfo type)
    {
        var containerNameAttribute = (ContainerNameAttribute)type.GetCustomAttribute(typeof(ContainerNameAttribute));
        var containerName = containerNameAttribute is null
            ? type.Name.ToLowerInvariant()
            : containerNameAttribute.Name.ToLowerInvariant();

        var index = containerName.IndexOf("`", StringComparison.Ordinal);
        if (index > -1)
        {
            containerName = containerName[..index];
        }

        return containerName;
    }

    private static string GetPartitionKey(Type type)
    {
        var properties = type.GetProperties();
        var partitionKey = string.Empty;
        foreach (var propertyInfo in properties)
        {
            var pk = (PartitionKeyAttribute)propertyInfo.GetCustomAttribute(typeof(PartitionKeyAttribute));
            if (pk is null)
            {
                continue;
            }

            partitionKey = propertyInfo.Name;
            partitionKey = partitionKey[..1].ToLowerInvariant() + partitionKey[1..];
            break;
        }

        return string.IsNullOrWhiteSpace(partitionKey) ? "/id" : $"/{partitionKey}";
    }

    private static PartitionKey GetPartitionKeyValue(T obj)
    {
        var properties = typeof(T).GetProperties();
        foreach (var propertyInfo in properties)
        {
            var pk = (PartitionKeyAttribute)propertyInfo.GetCustomAttribute(typeof(PartitionKeyAttribute));
            if (pk is null)
            {
                continue;
            }

            return new PartitionKey(propertyInfo.GetValue(obj)?.ToString() ?? obj.Id);
        }

        return new PartitionKey(obj.Id);
    }
}
