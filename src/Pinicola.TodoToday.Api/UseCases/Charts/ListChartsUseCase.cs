using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public interface IListChartsUseCase
{
    Task<ImmutableList<ChartSummary>> ExecuteAsync(CancellationToken ct);
}

public class ListChartsUseCase(IChartStorageService storage) : IListChartsUseCase
{
    public Task<ImmutableList<ChartSummary>> ExecuteAsync(CancellationToken ct)
    {
        return storage.ListChartsAsync(ct);
    }
}
