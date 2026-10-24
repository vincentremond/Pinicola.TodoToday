using Pinicola.TodoToday.Domain.Extensions;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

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
