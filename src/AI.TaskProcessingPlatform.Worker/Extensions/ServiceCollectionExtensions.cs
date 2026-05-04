using AI.TaskProcessingPlatform.Application.Interfaces.Caching;
using AI.TaskProcessingPlatform.Application.Interfaces.Security;
using AI.TaskProcessingPlatform.Application.Interfaces.System;
using AI.TaskProcessingPlatform.Application.Services;
using AI.TaskProcessingPlatform.Infrastructure.Cache;
using AI.TaskProcessingPlatform.Infrastructure.Messaging;
using AI.TaskProcessingPlatform.Infrastructure.Persistence.Context;
using AI.TaskProcessingPlatform.Worker.Consumers;
using AI.TaskProcessingPlatform.Worker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AI.TaskProcessingPlatform.Worker.Extensions;

public static class ServiceCollectionExtensions
{
    private const string DefaultConnectionName = "DefaultConnection";

    public static IServiceCollection AddWorkerServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AddOptions(services, configuration);
        AddPersistence(services, configuration);
        AddCaching(services, configuration);

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<ICurrentUserService, WorkerCurrentUserService>();

        services.AddHttpClient<IAiTaskProcessor, OllamaTaskProcessor>((provider, client) =>
        {
            var options = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<OllamaOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(120);
        });

        services.AddScoped<MockAiTaskProcessor>();
        services.AddScoped<ITaskExecutionService, TaskExecutionService>();

        services.AddHostedService<TaskCreatedConsumer>();

        return services;
    }

    private static void AddOptions(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<RabbitMqOptions>()
            .Bind(configuration.GetSection(RabbitMqOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<RedisOptions>()
            .Bind(configuration.GetSection(RedisOptions.SectionName))
            .ValidateOnStart();

        services.AddOptions<TaskProcessingOptions>()
            .Bind(configuration.GetSection(TaskProcessingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<OllamaOptions>()
            .Bind(configuration.GetSection(OllamaOptions.SectionName));
    }

    private static void AddPersistence(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DefaultConnectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"ConnectionStrings:{DefaultConnectionName} is required for Worker.");
        }

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseMySQL(connectionString);
            options.ConfigureWarnings(warnings =>
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning));

            options.EnableDetailedErrors(false);
            options.EnableSensitiveDataLogging(false);
        });
    }

    private static void AddCaching(IServiceCollection services, IConfiguration configuration)
    {
        var redisOptions = configuration.GetSection(RedisOptions.SectionName).Get<RedisOptions>() ?? new RedisOptions();

        if (!string.IsNullOrWhiteSpace(redisOptions.ConnectionString))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisOptions.ConnectionString;
                options.InstanceName = redisOptions.InstanceName;
            });
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        services.AddScoped<ICacheService, DistributedCacheService>();
    }
}
