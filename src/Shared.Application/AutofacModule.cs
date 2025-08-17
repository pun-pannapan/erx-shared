using Autofac;
using FluentValidation;
using MediatR;
using MediatR.Extensions.Autofac.DependencyInjection;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;
using Shared.Application.Mediator;
using Shared.Application.PipelineBehaviors;
using System.Reflection;
using Module = Autofac.Module;

namespace Shared.Application;

public class AutofacModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly()).AsImplementedInterfaces();
        builder.RegisterAssemblyTypes(typeof(IMediator).GetTypeInfo().Assembly).AsImplementedInterfaces();

        var configuration = MediatRConfigurationBuilder
            .Create(Assembly.GetExecutingAssembly())
            .WithAllOpenGenericHandlerTypesRegistered()
            .WithRegistrationScope(RegistrationScope.Scoped)
            .WithCustomPipelineBehaviors(new[]
            {
                typeof(LoggingBehavior<,>),
                typeof(FilterRequestBehavior<,>),
                typeof(PaginationRequestBehavior<,>),
                typeof(AzureAdHttpContextBehavior<,>),
                typeof(OktaHttpContextBehavior<,>),
                typeof(ApiKeyHttpContextBehavior<,>),
                typeof(ValidationBehavior<,>)
            })
            .UseMediatorType(typeof(CustomMediator))
            .Build();
        builder.RegisterMediatR(configuration);

        ValidatorOptions.Global.DisplayNameResolver = (type, member, expression) => $"{type?.Name}.{member?.Name}";
        ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;
    }
}