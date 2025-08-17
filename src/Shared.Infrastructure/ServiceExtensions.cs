using Autofac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Quartz;
using Shared.Infrastructure.Options;
using System.Net.Http.Headers;

namespace Shared.Infrastructure;

public static class ServiceExtensions
{
    public static IServiceCollection AddRedisCacheOptions(this IServiceCollection services, IHostBuilder host, Action<RedisCacheOptions> options)
    {
        services.Configure(options);
        host.ConfigureContainer<ContainerBuilder>(container => container.RegisterModule<RedisModule>());
        return services;
    }

    public static IServiceCollection AddCosmosDbOptions(this IServiceCollection services, IHostBuilder host, Action<CosmosDbOptions> options)
    {
        services.Configure(options);
        host.ConfigureContainer<ContainerBuilder>(container => container.RegisterModule<CosmosDbModule>());
        return services;
    }

    public static IServiceCollection AddApexOptions(this IServiceCollection services, IHostBuilder host, Action<AlphaPointOptions> options)
    {
        services.Configure(options);
        host.ConfigureContainer<ContainerBuilder>(container => container.RegisterModule<MySqlModule>());

        services.AddHttpClient("ApexService", (s, c) =>
        {
            var opt = s.GetRequiredService<IOptions<AlphaPointOptions>>();
            var url = opt.Value.ApexUrl;
            c.BaseAddress = new Uri(url);
            c.DefaultRequestHeaders
                .Accept
                .Add(new MediaTypeWithQualityHeaderValue("application/json"));
        });

        services.AddHttpClient("WithdrawConfirmation", (s, c) =>
        {
            var opt = s.GetRequiredService<IOptions<AlphaPointOptions>>();
            var url = opt.Value.WithdrawConfirmationUrl;
            c.BaseAddress = new Uri(url);
            c.DefaultRequestHeaders
                .Accept
                .Add(new MediaTypeWithQualityHeaderValue("application/json"));
        });
        return services;
    }

    public static IServiceCollection AddSendGridOptions(this IServiceCollection services, IHostBuilder host, Action<SendGridOptions> options = null)
    {
        if (options is null)
        {
            services.AddOptions<SendGridOptions>().BindConfiguration("SendGrid");
        }
        else
        {
            services.Configure(options);
        }

        host.ConfigureContainer<ContainerBuilder>(container => container.RegisterModule<SendGridModule>());
        return services;
    }

    public static IServiceCollection AddBlobOptions(this IServiceCollection services, IHostBuilder host, IConfiguration configuration)
    {
        services.AddOptions<BlobOptions>().BindConfiguration("BlobService")
            .Configure(e =>
            {
                e.ApiKey = configuration["BlobService:InvestorStorage:ApiKey"];
            });

        host.ConfigureContainer<ContainerBuilder>(container => container.RegisterModule<BlobModule>());
        return services;
    }

    public static IServiceCollection AddQuartzScheduler(this IServiceCollection services, Action<IServiceCollectionQuartzConfigurator> quartzConfiguration)
    {
        services.AddQuartz(quartzConfiguration);
        services.AddQuartzHostedService(options =>
        {
            options.AwaitApplicationStarted = true;
            options.WaitForJobsToComplete = true;
            options.StartDelay = TimeSpan.FromSeconds(10);
        });
        return services;
    }

    public static void AddJobAndTrigger<T>(this IServiceCollectionQuartzConfigurator quartz, IConfiguration config) where T : IJob
    {
        // Use the name of the IJob as the appsettings.json key
        var jobName = typeof(T).Name;

        // Try and load the schedule from configuration
        var configKey = $"Schedule:{jobName}";
        var cronSchedule = config[configKey];

        // Some minor validation
        if (string.IsNullOrEmpty(cronSchedule))
        {
            throw new Exception($"No Quartz.NET Cron schedule found for job in configuration at {configKey}");
        }

        // register the job as before
        var jobKey = JobKey.Create(jobName);
        quartz.AddJob<T>(opts => opts.WithIdentity(jobKey));

        quartz.AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity(jobName + "-trigger")
                .WithCronSchedule(cronSchedule) // use the schedule from configuration
        );
    }
}
