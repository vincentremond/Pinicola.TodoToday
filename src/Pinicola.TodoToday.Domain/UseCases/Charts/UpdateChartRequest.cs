namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public record UpdateChartRequest
{
    public required string Name { get; init; }
}
