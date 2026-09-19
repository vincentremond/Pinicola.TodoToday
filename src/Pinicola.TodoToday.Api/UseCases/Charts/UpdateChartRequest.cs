namespace Pinicola.TodoToday.Api.UseCases.Charts;

public record UpdateChartRequest
{
    public required string Name { get; init; }
}
