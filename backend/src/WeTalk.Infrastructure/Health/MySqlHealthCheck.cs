using Microsoft.Extensions.Diagnostics.HealthChecks;
using MySqlConnector;

namespace WeTalk.Infrastructure.Health;

internal sealed class MySqlHealthCheck(string connectionString) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new MySqlConnection(connectionString);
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
