namespace Pinicola.TodoToday.Api.UseCases.Charts;

public record CreateChartRequest
{
    public required string Name { get; init; }
}
