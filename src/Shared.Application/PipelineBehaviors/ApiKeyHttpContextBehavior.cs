using MediatR;
using Microsoft.AspNetCore.Http;
using Shared.Application.DataTransferObjects;
using Shared.Application.Interfaces;
using Shared.Domain.Models;
using System.Security.Claims;

namespace Shared.Application.PipelineBehaviors;

internal class ApiKeyHttpContextBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IApiKeyRequest, IRequest<TResponse>
{
    private readonly IHttpContextAccessor _httpContext;
    private readonly IDbRepository<Organization> _repository;

    public ApiKeyHttpContextBehavior(IHttpContextAccessor httpContext, IDbRepository<Organization> repository)
    {
        _httpContext = httpContext;
        _repository = repository;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        request.ApiKey = _httpContext?.HttpContext?.User?.Claims.FirstOrDefault(e => e.Type == ClaimTypes.NameIdentifier)?.Value;
        request.OrganizationId = _httpContext?.HttpContext?.User?.Claims.FirstOrDefault(e => e.Type == ClaimTypes.Name)?.Value ?? request.OrganizationId;
        if (string.IsNullOrWhiteSpace(request.OrganizationId)) return await next();

        var organization = await _repository.GetEntityByIdAsync(request.OrganizationId, cancellationToken: cancellationToken);
        if (organization is not null)
        {
            request.InitializationVector = organization.InitializationVector;
        }
        return await next();
    }
}
