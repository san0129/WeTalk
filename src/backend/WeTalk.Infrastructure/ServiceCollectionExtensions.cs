using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace WeTalk.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<DependencyOptions>()
            .Bind(configuration.GetSection(DependencyOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.MySql), "MySQL configuration is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Redis), "Redis configuration is required.")
            .ValidateOnStart();

        services.AddHealthChecks()
            .AddCheck<MySqlHealthCheck>("mysql", tags: ["ready", "dependencies"])
            .AddCheck<RedisHealthCheck>("redis", tags: ["ready", "dependencies"]);

        return services;
    }
}
