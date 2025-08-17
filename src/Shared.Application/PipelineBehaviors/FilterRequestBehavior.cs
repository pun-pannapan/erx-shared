using MediatR;
using Microsoft.AspNetCore.Http;
using Shared.Application.DataTransferObjects;

namespace Shared.Application.PipelineBehaviors;

internal class FilterRequestBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IFilterRequest, IRequest<TResponse>
{
    private readonly IHttpContextAccessor _httpContext;

    public FilterRequestBehavior(IHttpContextAccessor httpContext)
    {
        _httpContext = httpContext;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        request.Filters = new Dictionary<string, string>();
        foreach (var query in _httpContext.HttpContext.Request.Query)
        {
            request.Filters.Add(query.Key.ToLowerInvariant(), query.Value);
        }

        return await next();
    }
}
