namespace Pinicola.TodoToday.Api.UseCases.Charts;

public union DeleteChartResult(
    DeleteChartResult.NotFound,
    DeleteChartResult.Success
)
{
    public sealed record NotFound;

    public sealed record Success;
}
