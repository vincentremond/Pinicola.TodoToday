using Pinicola.TodoToday.Domain.Extensions;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public interface IGetChartUseCase
{
    Task<GetChartResult> ExecuteAsync(Guid id, CancellationToken ct);
}

public class GetChartUseCase(IChartStorageService storage) : IGetChartUseCase
{
    public Task<GetChartResult> ExecuteAsync(Guid id, CancellationToken ct)
    {
        return storage.GetChartAsync(id, ct).MapAsync(
            GetChartResult.AsSuccess,
            GetChartResult.AsNotFound
        );
    }
}
