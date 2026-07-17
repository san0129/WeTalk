using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace WeTalk.Infrastructure;

internal sealed class RedisHealthCheck(IOptions<DependencyOptions> options) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await ConnectionMultiplexer.ConnectAsync(options.Value.Redis);
            var latency = await connection.GetDatabase().PingAsync();
            return HealthCheckResult.Healthy("Redis is reachable.", new Dictionary<string, object>
            {
                ["latencyMs"] = latency.TotalMilliseconds
            });
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Redis is unavailable.", exception);
        }
    }
}
