using Okta.AspNetCore;

namespace Shared.Api.Authentication;

public static class AuthenticationScheme
{
    public const string OktaScheme = OktaDefaults.ApiAuthenticationScheme;
    public const string ApiKeyScheme = "ApiKey";
    public const string AzureActiveDirectoryScheme = "AzureActiveDirectory";
}
