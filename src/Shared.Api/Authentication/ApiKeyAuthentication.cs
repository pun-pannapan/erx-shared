using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Application.Interfaces;
using Shared.Domain.Models;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Shared.Api.Authentication;

public class ApiKeyAuthentication : AuthenticationHandler<ApiKeyAuthenticationOptions>
{
    public static string AuthenticationHeaderKey = "x-api-key";
    private readonly IStringHasher _hasher;
    private readonly IDbRepository<ApiKey> _repository;

    public ApiKeyAuthentication(
        IOptionsMonitor<ApiKeyAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IStringHasher hasher,
        IDbRepository<ApiKey> repository) : base(options, logger, encoder, clock)
    {
        _hasher = hasher;
        _repository = repository;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        try
        {
            if (!Request.Headers.TryGetValue(AuthenticationHeaderKey, out var key) || string.IsNullOrWhiteSpace(key))
            {
                return AuthenticateResult.NoResult();
            }

            var hashedKey = _hasher.Sha256Hash(key);
            var model = await _repository.GetEntityByIdAsync(hashedKey);
            if (model is null || model.IsDeleted)
            {
                return AuthenticateResult.NoResult();
            }

            var identity = new ClaimsIdentity(Scheme.Name);
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, model.Id, ClaimValueTypes.String, AuthenticationHeaderKey));
            identity.AddClaim(new Claim(ClaimTypes.Name, model.OrganizationId, ClaimValueTypes.String, AuthenticationHeaderKey));
            var principal = new ClaimsPrincipal(identity);
            return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
        }
        catch
        {
            return AuthenticateResult.NoResult();
        }
    }
}
