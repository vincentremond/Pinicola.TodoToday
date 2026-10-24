using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public interface IDeleteChartUseCase
{
    Task<DeleteChartResult> ExecuteAsync(Guid id, CancellationToken ct);
}

public class DeleteChartUseCase(IChartStorageService storage) : IDeleteChartUseCase
{
    public async Task<DeleteChartResult> ExecuteAsync(Guid id, CancellationToken ct)
    {
        var chart = await storage.GetChartAsync(id, ct);
        if (chart is null)
        {
            return new DeleteChartResult.NotFound();
        }

        await storage.DeleteChartAsync(id, ct);
        return new DeleteChartResult.Success();
    }
}
