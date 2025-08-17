using MediatR;
using Microsoft.AspNetCore.Http;
using Shared.Application.DataTransferObjects;
using Shared.Application.Interfaces;
using Shared.Domain.Models.Legacy;
using System.Security.Claims;

namespace Shared.Application.PipelineBehaviors;

internal class OktaHttpContextBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : OktaRequest, IRequest<TResponse>
{
    private readonly IHttpContextAccessor _httpContext;
    private readonly IDbRepository<Investor> _repository;

    public OktaHttpContextBehavior(IHttpContextAccessor httpContext, IDbRepository<Investor> repository)
    {
        _httpContext = httpContext;
        _repository = repository;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var oktaId = _httpContext.HttpContext.User.Claims.FirstOrDefault(e => e.Type == "uid")?.Value;
        var email = _httpContext.HttpContext.User.Claims.FirstOrDefault(e => e.Type == ClaimTypes.NameIdentifier)?.Value;
        request.OktaId = string.IsNullOrWhiteSpace(request.OktaId) ? oktaId : request.OktaId;
        request.EmailAddress = string.IsNullOrWhiteSpace(request.EmailAddress) ? email : request.EmailAddress;
        if (string.IsNullOrWhiteSpace(request.OktaId))
        {
            return await next();
        }
        var key = $"N.{nameof(OktaHttpContextBehavior<TRequest, TResponse>)}.{oktaId}";
        request.Investor = (await _repository.QueryAsync(
                e => e,
                e => e.OktaId == request.OktaId,
                key,
                TimeSpan.FromMinutes(30),
                cancellationToken: cancellationToken))
            .FirstOrDefault();
        request.InvestorId = request.Investor?.Id;
        if (string.IsNullOrWhiteSpace(request.InvestorId)) return await next();
        var id = Uuid.Parse(request.InvestorId);
        request.InvestorGuid = id.ToGuid().ToString("N");
        return await next();
    }
}
