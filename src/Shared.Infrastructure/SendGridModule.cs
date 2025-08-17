using Autofac;
using Microsoft.Extensions.Options;
using SendGrid;
using Shared.Infrastructure.Options;

namespace Shared.Infrastructure;

internal class SendGridModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(e =>
        {
            var config = e.Resolve<IOptions<SendGridOptions>>();
            return new SendGridClient(config.Value.ApiKey);
        }).AsImplementedInterfaces();
    }
}
