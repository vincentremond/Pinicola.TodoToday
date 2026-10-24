namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public record CreateChartRequest
{
    public required string Name { get; init; }
}
