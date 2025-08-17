using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using Okta.AspNetCore;
using Shared.Api.Authentication;
using Shared.Api.SwaggerConfigs;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using AuthenticationScheme = Shared.Api.Authentication.AuthenticationScheme;

namespace Shared.Api;

public static class ServiceExtensions
{
    public static IServiceCollection AddJsonOptions(this IServiceCollection services)
    {
        services.AddOptions<JsonSerializerOptions>()
            .Configure(options =>
            {
                options.PropertyNameCaseInsensitive = false;
                options.NumberHandling = JsonNumberHandling.AllowReadingFromString;
                options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

                options.Converters.Add(new JsonStringEnumConverter());
            });

        return services;
    }

    public static IServiceCollection AddServiceHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks();
        return services;
    }

    public static IServiceCollection AddApiVersion(this IServiceCollection services)
    {
        services
            .AddEndpointsApiExplorer()
            .AddApiVersioning(options =>
            {
                // reporting api versions will return the headers "api-supported-versions" and "api-deprecated-versions"
                options.ReportApiVersions = true;
                options.ErrorResponses = new UnsupportedApiVersion();
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
            })
            .AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>()
            .AddVersionedApiExplorer(options =>
            {
                // add the versioned api explorer, which also adds IApiVersionDescriptionProvider service
                // note: the specified format code will format the version as "'v'major[.minor][-status]"
                options.GroupNameFormat = "'v'VVV";

                // note: this option is only necessary when versioning by url segment. the SubstitutionFormat
                // can also be used to control the format of the API version in route templates
                options.SubstituteApiVersionInUrl = true;
            });
        return services;
    }

    public static IServiceCollection AddSwaggerComments<T>(this IServiceCollection services, Action<OpenApiSecurityScheme> securityScheme = null)
    {
        services.AddSwaggerGen(options =>
        {
            // add a custom operation filter which sets default values
            options.OperationFilter<SwaggerDefaultValues>();

            var xmlFile = $"{typeof(T).Assembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            options.IncludeXmlComments(xmlPath, true);

            if (securityScheme is null) return;

            var scheme = new OpenApiSecurityScheme();
            securityScheme.Invoke(scheme);
            options.AddSecurityDefinition(scheme.Name, scheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[]{}
                }
            });
        });
        return services;
    }

    public static IServiceCollection AddAzureActiveDirectoryAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMicrosoftIdentityWebApiAuthentication(configuration, jwtBearerScheme: AuthenticationScheme.AzureActiveDirectoryScheme);
        return services;
    }

    public static IServiceCollection AddOktaAuthentication(this IServiceCollection services, Action<OktaWebApiOptions> options)
    {
        var opts = new OktaWebApiOptions();
        options.Invoke(opts);
        services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = OktaDefaults.ApiAuthenticationScheme;
                opt.DefaultChallengeScheme = OktaDefaults.ApiAuthenticationScheme;
                opt.DefaultSignInScheme = OktaDefaults.ApiAuthenticationScheme;
            })
            .AddOktaWebApi(opts);
        return services;
    }

    public static IServiceCollection AddApiKeyAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = AuthenticationScheme.ApiKeyScheme;
            })
            .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthentication>(AuthenticationScheme.ApiKeyScheme, options =>
            {
                options.HeaderKey = ApiKeyAuthentication.AuthenticationHeaderKey;
            });
        return services;
    }
}
