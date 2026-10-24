using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public union GetChartResult(
    GetChartResult.NotFound,
    GetChartResult.Success
)
{
    public sealed record NotFound;

    public sealed record Success(Chart Chart);

    public static GetChartResult AsNotFound() => new NotFound();
    public static GetChartResult AsSuccess(Chart chart) => new Success(chart);
}
