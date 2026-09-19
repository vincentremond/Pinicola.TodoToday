using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public class DeleteChartUseCase(IChartStorageService storage)
{
    public Task<bool> ExecuteAsync(Guid id, CancellationToken ct)
    {
        return storage.DeleteChartAsync(id, ct);
    }
}
