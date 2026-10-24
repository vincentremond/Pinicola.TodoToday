using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public union RolloverChartResult(RolloverChartResult.Success, RolloverChartResult.NotFound)
{

    public sealed record Success(Chart NewChart);

    public sealed record NotFound;
}
