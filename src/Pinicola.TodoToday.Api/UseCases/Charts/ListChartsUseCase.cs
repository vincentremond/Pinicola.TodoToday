using Pinicola.TodoToday.Api.Extensions;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public interface IListChartsUseCase
{
    Task<ListChartsResult> ExecuteAsync(CancellationToken ct);
}

public class ListChartsUseCase(IChartStorageService storage) : IListChartsUseCase
{
    public Task<ListChartsResult> ExecuteAsync(CancellationToken ct)
    {
        return storage.ListChartsAsync(ct).MapAsync(
            ListChartsResult.ChartSummary.FromChart,
            ListChartsResult.FromChartSummaries
        );
    }
}
