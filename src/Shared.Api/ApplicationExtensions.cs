using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.Interfaces;

namespace Shared.Api;

public static class ApplicationExtensions
{
    public static IApplicationBuilder UseServiceHealthChecks(this IApplicationBuilder app, string path = "/health")
    {
        app.UseHealthChecks(path);
        return app;
    }

    public static IApplicationBuilder UseSwaggerPage(this IApplicationBuilder app, string gatewayUri)
    {
        var provider = app.ApplicationServices.GetRequiredService<IApiVersionDescriptionProvider>();

        app
            .UseSwagger(options =>
            {
                options.RouteTemplate = "api-docs/{documentName}/swagger.json";
#if !DEBUG
                options.PreSerializeFilters.Add((swagger, request) =>
                {
                    swagger.Servers = new List<Microsoft.OpenApi.Models.OpenApiServer>
                    {
                        new() { Url = gatewayUri }
                    };
                });
#endif
            })
            .UseSwaggerUI(options =>
            {
                options.RoutePrefix = "api-docs";
                options.ConfigObject.DisplayRequestDuration = true;
                foreach (var description in provider.ApiVersionDescriptions)
                {
                    options.SwaggerEndpoint($"{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
                }
            });

        return app;
    }

    public static WebApplication MapReleaseEndpoint(this WebApplication app)
    {
        app.MapGet("release", ([FromServices] IConfiguration config) => Results.Ok(new
        {
            release = config["Release"],
            sha = config["Sha"],
            environment = config["ASPNETCORE_ENVIRONMENT"]
        }));
        return app;
    }

    public static WebApplication MapIpAddressEndpoint(this WebApplication app)
    {

        app.MapGet("ip", async ([FromServices] IHttpClientFactory factory, [FromServices] IJsonSerializer jsonSerializer) =>
        {
            using var client = factory.CreateClient();
            client.BaseAddress = new Uri("https://api.ipify.org");
            using var response = await client.GetAsync("?format=json");
            if (!response.IsSuccessStatusCode)
            {
                return Results.BadRequest();
            }

            var content = await response.Content.ReadAsStringAsync();
            var obj = jsonSerializer.Deserialize<object>(content);
            return Results.Ok(obj);
        });
        return app;
    }
}
