using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public interface IUpdateChartUseCase
{
    Task<UpdateChartResult> ExecuteAsync(Guid id, UpdateChartRequest request, CancellationToken ct);
}

public class UpdateChartUseCase(IChartStorageService storage) : IUpdateChartUseCase
{
    public async Task<UpdateChartResult> ExecuteAsync(Guid id, UpdateChartRequest request, CancellationToken ct)
    {
        var chart = await storage.GetChartAsync(id, ct);
        if (chart is null)
        {
            return new UpdateChartResult.NotFound();
        }

        if (chart.IsReadOnly)
        {
            return new UpdateChartResult.ChartIsReadOnly();
        }

        var updated = chart with
        {
            Name = request.Name,
            UpdatedAt = DateTimeOffset.UtcNow,
        };

        await storage.SaveChartAsync(updated, ct);
        return new UpdateChartResult.Success(updated);
    }
}
