using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.Services;

public interface IChartStorageService
{
    Task<ImmutableList<Chart>> ListChartsAsync(CancellationToken ct);

    Task<Chart?> GetChartAsync(Guid id, CancellationToken ct);

    Task<Chart> SaveChartAsync(Chart chart, CancellationToken ct);

    Task<bool> DeleteChartAsync(Guid id, CancellationToken ct);
}
