using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace WeTalk.Infrastructure;

internal sealed class MySqlHealthCheck(IOptions<DependencyOptions> options) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new MySqlConnection(options.Value.MySql);
            await connection.OpenAsync(cancellationToken);
            await using var command = new MySqlCommand("SELECT 1", connection);
            await command.ExecuteScalarAsync(cancellationToken);
            return HealthCheckResult.Healthy("MySQL is reachable.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("MySQL is unavailable.", exception);
        }
    }
}
