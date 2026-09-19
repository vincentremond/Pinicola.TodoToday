using Pinicola.TodoToday.Api.Extensions;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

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
