using MediatR;
using Microsoft.AspNetCore.Http;
using Shared.Domain.DataTransferObjects;

namespace Shared.Application.PipelineBehaviors;

internal class PaginationRequestBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IPaginationRequest, IRequest<TResponse>
{
    private readonly IHttpContextAccessor _httpContext;

    public PaginationRequestBehavior(IHttpContextAccessor httpContext)
    {
        _httpContext = httpContext;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        request.Page = _httpContext.HttpContext.Request.Query.TryGetValue("page", out var page) &&
                       int.TryParse(page, out var p) &&
                       p > 0 ? p : 1;

        request.PageSize = _httpContext.HttpContext.Request.Query.TryGetValue("pageSize", out var pageSize) &&
                           int.TryParse(pageSize, out var s) &&
                           s > 0 ? s : 10;

        return await next();
    }
}
