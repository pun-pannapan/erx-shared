using MediatR;
using Microsoft.AspNetCore.Http;
using Shared.Application.DataTransferObjects;

namespace Shared.Application.PipelineBehaviors;

internal class AzureAdHttpContextBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IAzureAdRequest, IRequest<TResponse>
{
    private readonly IHttpContextAccessor _httpContext;

    public AzureAdHttpContextBehavior(IHttpContextAccessor httpContext)
    {
        _httpContext = httpContext;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        request.Name = _httpContext?.HttpContext?.User?.Claims.FirstOrDefault(e => e.Type == "name")?.Value ?? request.Name;
        return await next();
    }
}
