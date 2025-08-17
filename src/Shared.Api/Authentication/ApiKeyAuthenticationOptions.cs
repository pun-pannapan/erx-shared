using Microsoft.AspNetCore.Authentication;

namespace Shared.Api.Authentication;

public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
    public string HeaderKey { get; set; }
}
