using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public class GetChartUseCase(IChartStorageService storage)
{
    public Task<Chart?> ExecuteAsync(Guid id, CancellationToken ct)
    {
        return storage.GetChartAsync(id, ct);
    }
}
