using Autofac;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Options;
using Shared.Infrastructure.Services;

namespace Shared.Infrastructure;

internal class CosmosDbModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(e =>
            {
                var options = new CosmosClientOptions
                {
                    SerializerOptions = new CosmosSerializationOptions
                    {
                        PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                    },
                    ConnectionMode = ConnectionMode.Direct
                };
                var cosmosDbOptions = e.Resolve<IOptions<CosmosDbOptions>>();
                return new CosmosClient(cosmosDbOptions.Value.ConnectionString, options);
            })
            .OnPreparing(e =>
            {
                var options = e.Context.Resolve<IOptions<CosmosDbOptions>>();
                if (options is null || string.IsNullOrWhiteSpace(options.Value?.ConnectionString))
                {
                    throw new ArgumentException($"{nameof(CosmosDbOptions)} was not configured");
                }
            })
            .AsSelf()
            .SingleInstance();

        builder.RegisterGenericDecorator(typeof(CosmosDbCacheService<>), typeof(IDbRepository<>));

        builder.RegisterGeneric(typeof(CosmosDbService<>))
            .SingleInstance()
            .AsImplementedInterfaces();
    }
}
