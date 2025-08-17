using Autofac;
using Microsoft.Extensions.Options;
using Shared.Infrastructure.Options;
using StackExchange.Redis;
using System.Security.Authentication;

namespace Shared.Infrastructure;

internal class RedisModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(e =>
            {
                var options = e.Resolve<IOptions<RedisCacheOptions>>();
                var connection = ConnectionMultiplexer.Connect(options.Value.ConnectionString, configurationOptions =>
                {
                    configurationOptions.ConnectRetry = 10;
                    configurationOptions.ConnectTimeout = 20000;
                    configurationOptions.AsyncTimeout = 20000;
                    configurationOptions.SslProtocols = SslProtocols.Tls12;
                    configurationOptions.SyncTimeout = 20000;
                });
                return connection;
            })
            .OnPreparing(e =>
            {
                var options = e.Context.Resolve<IOptions<RedisCacheOptions>>();
                if (string.IsNullOrWhiteSpace(options.Value.ConnectionString))
                {
                    throw new ArgumentException($"{nameof(RedisCacheOptions)} was not configured");
                }
            })
            .AsImplementedInterfaces()
            .SingleInstance();

        builder.Register(e =>
        {
            var multiplexer = e.Resolve<IConnectionMultiplexer>();
            return multiplexer.GetDatabase();
        }).AsImplementedInterfaces().InstancePerLifetimeScope();
    }
}
