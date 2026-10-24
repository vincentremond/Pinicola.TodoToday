using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public union UpdateChartResult(
    UpdateChartResult.NotFound,
    UpdateChartResult.ChartIsReadOnly,
    UpdateChartResult.Success
)
{
    public sealed record NotFound;

    public sealed record ChartIsReadOnly;

    public sealed record Success(Chart Chart);
}
