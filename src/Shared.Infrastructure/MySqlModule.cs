using Autofac;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Options;
using Shared.Infrastructure.Services;

namespace Shared.Infrastructure;

internal class MySqlModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(e =>
        {
            var options = e.Resolve<IOptions<AlphaPointOptions>>();
            return new MySqlConnection(options.Value.ConnectionString);
        }).AsSelf().AsImplementedInterfaces();

        builder.RegisterDecorator<MySqlCacheRepository, IMySqlRepository>();
    }
}
