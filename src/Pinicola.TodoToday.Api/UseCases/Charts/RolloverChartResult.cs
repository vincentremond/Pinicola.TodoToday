using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public union RolloverChartResult(RolloverChartResult.Success, RolloverChartResult.NotFound)
{

    public sealed record Success(Chart NewChart);

    public sealed record NotFound;
}
