using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public union UpdateChartResult(
    UpdateChartResult.NotFound,
    UpdateChartResult.Success
)
{
    public sealed record NotFound;
    public sealed record Success(Chart Chart);
}
