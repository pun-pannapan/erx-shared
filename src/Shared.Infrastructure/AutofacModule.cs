using Autofac;
using Shared.Infrastructure.Services;
using System.Reflection;
using Module = Autofac.Module;

namespace Shared.Infrastructure;

public class AutofacModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
            .AsImplementedInterfaces();

        builder.RegisterModule<Application.AutofacModule>();

        builder.RegisterGeneric(typeof(BackgroundQueueService<>)).AsImplementedInterfaces();
    }
}
