using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public class UpdateChartUseCase(IChartStorageService storage)
{
    public async Task<Chart?> ExecuteAsync(Guid id, UpdateChartRequest request, CancellationToken ct)
    {
        var chart = await storage.GetChartAsync(id, ct);
        if (chart is null)
        {
            return null;
        }

        var updated = chart with
        {
            Name = request.Name,
            UpdatedAt = DateTimeOffset.UtcNow,
        };

        await storage.SaveChartAsync(updated, ct);
        return updated;
    }
}
