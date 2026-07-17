using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using WeTalk.Infrastructure.Health;
using WeTalk.Infrastructure.Persistence;

namespace WeTalk.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var mysql = RequiredConnectionString(configuration, "MySql");
        var redis = RequiredConnectionString(configuration, "Redis");

        services.AddDbContext<WeTalkDbContext>(options =>
            options.UseMySql(mysql, new MySqlServerVersion(new Version(8, 4, 0))));
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(ConfigurationOptions.Parse(redis)));
        services.AddHealthChecks()
            .AddCheck("mysql", new MySqlHealthCheck(mysql), tags: ["ready", "database"])
            .AddCheck<RedisHealthCheck>("redis", tags: ["ready", "cache"]);

        return services;
    }

    private static string RequiredConnectionString(IConfiguration configuration, string name)
    {
        var value = configuration.GetConnectionString(name);
        return !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidOperationException($"ConnectionStrings__{name} is required.");
    }
}
