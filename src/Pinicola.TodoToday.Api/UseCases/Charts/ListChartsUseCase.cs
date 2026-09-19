using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public class ListChartsUseCase(IChartStorageService storage)
{
    public Task<List<ChartSummary>> ExecuteAsync(CancellationToken ct)
    {
        return storage.ListChartsAsync(ct);
    }
}
