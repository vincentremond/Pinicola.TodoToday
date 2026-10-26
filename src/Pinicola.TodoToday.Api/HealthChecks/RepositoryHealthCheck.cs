using Microsoft.Extensions.Diagnostics.HealthChecks;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Api.HealthChecks;

public class RepositoryHealthCheck(IChartStorageService storageService) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await storageService.ListChartsAsync(cancellationToken);
            return HealthCheckResult.Healthy("Repository is available.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Repository is unavailable.", ex);
        }
    }
}
