using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public interface IDeleteChartUseCase
{
    Task<DeleteChartResult> ExecuteAsync(Guid id, CancellationToken ct);
}

public class DeleteChartUseCase(IChartStorageService storage) : IDeleteChartUseCase
{
    public async Task<DeleteChartResult> ExecuteAsync(Guid id, CancellationToken ct)
    {
        var deleted = await storage.DeleteChartAsync(id, ct);
        return deleted ? new DeleteChartResult.Success() : new DeleteChartResult.NotFound();
    }
}
